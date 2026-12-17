using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace RemoteControl.Server
{
    /// <summary>
    /// Dai dien mot Client (may bi dieu khien) dang ket noi toi Server.
    /// Server dung doi tuong nay de gui lenh va nhan ket qua tu Client.
    /// </summary>
    public sealed class ServerSession
    {
        private readonly Socket _socket;
        private readonly ServerForm _form;
        private readonly object _sendLock = new object();

        private volatile bool _alive = true;

        private string _displayName;
        private string _pendingFileTarget;
        private string _pendingFileName;
        private long _pendingFileSize;

        public ServerSession(Socket socket, ServerForm form)
        {
            _socket = socket;
            _form = form;
        }

        public string DisplayName
        {
            get { return string.IsNullOrEmpty(_displayName) ? RemoteEndPoint() : _displayName; }
        }

        public bool IsAlive
        {
            get { return _alive; }
        }

        public string RemoteEndPoint()
        {
            try
            {
                return _socket.RemoteEndPoint?.ToString() ?? "?";
            }
            catch
            {
                return "?";
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }

        public void Start()
        {
            Thread t = new Thread(ReceiveLoop)
            {
                IsBackground = true,
                Name = "SessionReceive"
            };
            t.Start();
        }

        public void Close()
        {
            _alive = false;

            try { _socket.Shutdown(SocketShutdown.Both); } catch { }
            try { _socket.Close(); } catch { }
        }

        public void Send(byte type, byte[] data)
        {
            if (!_alive) return;

            lock (_sendLock)
            {
                try
                {
                    NetProtocol.Send(_socket, type, data);
                }
                catch
                {
                    _alive = false;
                }
            }
        }

        public void SendText(byte type, string text)
        {
            Send(type, Encoding.UTF8.GetBytes(text ?? string.Empty));
        }

        private void ReceiveLoop()
        {
            try
            {
                while (_alive)
                {
                    byte type;
                    byte[] data;
                    if (!NetProtocol.Receive(_socket, out type, out data)) break;

                    switch (type)
                    {
                        case MsgType.Command:
                            HandleCommand(Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.Calc:
                            _form.OnSessionCalc(this, Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.KeyLog:
                            _form.OnSessionKeyLog(this, Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.KeyLogFull:
                            _form.OnSessionKeyLogFull(this, Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.Screen:
                            _form.OnSessionScreen(this, data);
                            break;

                        case MsgType.Info:
                            _form.OnSessionInfo(this, Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.File:
                            HandleFileData(data);
                            break;

                        case MsgType.Log:
                            _form.OnSessionLog(this, Encoding.UTF8.GetString(data));
                            break;
                    }
                }
            }
            catch
            {
                // ignore
            }
            finally
            {
                _alive = false;
                _form.RemoveSession(this, "Client ngat ket noi: " + RemoteEndPoint());
            }
        }

        private void HandleCommand(string command)
        {
            if (string.IsNullOrEmpty(command)) return;

            int idx = command.IndexOf(':');
            string name = idx >= 0 ? command.Substring(0, idx) : command;
            string arg = idx >= 0 ? command.Substring(idx + 1) : string.Empty;

            switch (name)
            {
                case "HELLO":
                    _displayName = SanitizeName(arg);
                    _form.OnSessionHello(this);
                    break;

                case "CHAT":
                    _form.OnSessionChat(this, arg);
                    break;

                case "CHATTO":
                    {
                        int sep = arg.IndexOf(':');
                        if (sep > 0)
                        {
                            string target = arg.Substring(0, sep);
                            string message = arg.Substring(sep + 1);
                            _form.OnSessionPrivateChat(this, target, message);
                        }
                    }
                    break;

                case "CHATSRV":
                    _form.OnSessionChatToServer(this, arg);
                    break;

                case "FILE":
                    HandleFileInfo(arg);
                    break;
            }
        }

        #region Chat / File

        private static string SanitizeName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "Client";

            StringBuilder sb = new StringBuilder(name.Length);
            foreach (char c in name)
            {
                if (c == ':' || c == '|' || c == '\r' || c == '\n') continue;
                sb.Append(c);
            }

            string result = sb.ToString().Trim();
            return result.Length == 0 ? "Client" : result;
        }

        private void HandleFileInfo(string arg)
        {
            int last = arg.LastIndexOf(':');
            if (last <= 0)
            {
                SendText(MsgType.Log, "Loi: thong tin file khong hop le.");
                return;
            }

            int secondLast = arg.LastIndexOf(':', last - 1);
            if (secondLast < 0)
            {
                SendText(MsgType.Log, "Loi: thong tin file khong hop le.");
                return;
            }

            _pendingFileTarget = arg.Substring(0, secondLast);
            _pendingFileName = arg.Substring(secondLast + 1, last - secondLast - 1);

            long size;
            long.TryParse(arg.Substring(last + 1), out size);
            _pendingFileSize = size;

            if (string.IsNullOrEmpty(_pendingFileTarget) || string.IsNullOrEmpty(_pendingFileName))
            {
                _pendingFileTarget = null;
                _pendingFileName = null;
                return;
            }

            _form.Log("Client " + DisplayName + " gui file '" + _pendingFileName +
                      "' (" + _pendingFileSize + " bytes) toi " + _pendingFileTarget + ".");
        }

        private void HandleFileData(byte[] data)
        {
            string target = _pendingFileTarget;
            string fileName = _pendingFileName;
            string sender = DisplayName;

            _pendingFileTarget = null;
            _pendingFileName = null;
            _pendingFileSize = 0;

            if (string.IsNullOrEmpty(target) || string.IsNullOrEmpty(fileName))
            {
                _form.Log("Nhan du lieu file nhung thieu thong tin.");
                return;
            }

            _form.ForwardFile(sender, target, fileName, data);
        }

        #endregion
    }
}
