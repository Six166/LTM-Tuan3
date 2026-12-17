using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RemoteControl.Client
{
    /// <summary>
    /// Chuong trinh phia may bi dieu khien. Ket noi toi Server (may dieu khien),
    /// nhan va thuc thi cac lenh, dong thoi giu nguyen chuc nang chat cua TH2.
    /// </summary>
    public partial class ClientForm : Form
    {
        private TcpClient _client;
        private Socket _socket;
        private Thread _receiveThread;
        private volatile bool _connected;

        private readonly object _sendLock = new object();

        private readonly KeyLogger _keyLogger = new KeyLogger();
        private readonly StringBuilder _keylogBuffer = new StringBuilder();

        private volatile bool _screenRunning;
        private Thread _screenThread;

        private string _pendingFileSender;
        private string _pendingFileName;
        private long _pendingFileSize;

        public ClientForm()
        {
            InitializeComponent();

            _btnConnect.Click += (s, e) => Connect();
            _btnDisconnect.Click += (s, e) => Disconnect(true);
            _txtChatInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    SendChatMessage();
                }
            };
            _btnChatSend.Click += (s, e) => SendChatMessage();
            _btnSendFile.Click += (s, e) => SendFileToTarget();

            _keyLogger.KeyPressed += OnKeyPressed;
            FormClosing += (s, e) =>
            {
                StopScreen();
                if (_keyLogger.IsRunning) _keyLogger.Stop();
                Disconnect(false);
            };
        }

        #region Ket noi

        private void Connect()
        {
            if (_connected) return;

            string host = _txtHost.Text.Trim();
            int port;

            if (host.Length == 0)
            {
                MessageBox.Show("Hay nhap dia chi may chu.", "Loi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(_txtPort.Text.Trim(), out port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Cong khong hop le (1 - 65535).", "Loi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _client = new TcpClient();
                _client.NoDelay = true;

                IAsyncResult ar = _client.BeginConnect(host, port, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(5000))
                {
                    throw new Exception("Het thoi gian ket noi.");
                }

                _client.EndConnect(ar);
                _socket = _client.Client;
                _connected = true;

                _receiveThread = new Thread(ReceiveLoop)
                {
                    IsBackground = true,
                    Name = "ClientReceive"
                };
                _receiveThread.Start();

                UpdateConnectedUi(true);
                AddLog("Da ket noi toi " + host + ":" + port);

                SendCommand("HELLO:" + SanitizeName(_txtName.Text));
            }
            catch (Exception ex)
            {
                _connected = false;
                try { _client?.Close(); } catch { }
                _client = null;
                _socket = null;

                MessageBox.Show("Khong the ket noi: " + ex.Message, "Loi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Disconnect(bool log)
        {
            if (!_connected && _client == null && _socket == null) return;

            _connected = false;
            StopScreen();

            try { _socket?.Shutdown(SocketShutdown.Both); } catch { }
            try { _client?.Close(); } catch { }

            _socket = null;
            _client = null;

            UpdateConnectedUi(false);

            if (log) AddLog("Da ngat ket noi.");
        }

        private void ReceiveLoop()
        {
            Socket socket = _socket;

            try
            {
                while (_connected && socket != null)
                {
                    byte type;
                    byte[] data;
                    if (!NetProtocol.Receive(socket, out type, out data)) break;

                    switch (type)
                    {
                        case MsgType.Command:
                            HandleCommand(Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.Log:
                            AddLog(Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.Chat:
                            AppendChat(Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.PrivateChat:
                            AppendPrivateChat(Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.UserList:
                            HandleUserList(Encoding.UTF8.GetString(data));
                            break;

                        case MsgType.File:
                            HandleIncomingFile(data);
                            break;
                    }
                }
            }
            catch
            {
                // ignore
            }

            if (_connected)
            {
                _connected = false;
                if (!IsDisposed)
                {
                    try
                    {
                        BeginInvoke((Action)(() => HandleConnectionLost("Mat ket noi toi server.")));
                    }
                    catch
                    {
                        // ignore
                    }
                }
            }
        }

        private void HandleConnectionLost(string reason)
        {
            _connected = false;
            StopScreen();
            try { _socket?.Close(); } catch { }
            try { _client?.Close(); } catch { }
            _socket = null;
            _client = null;

            UpdateConnectedUi(false);
            AddLog(reason);
        }

        private void UpdateConnectedUi(bool connected)
        {
            _btnConnect.Enabled = !connected;
            _btnDisconnect.Enabled = connected;
            _txtHost.Enabled = !connected;
            _txtPort.Enabled = !connected;
            _txtName.Enabled = !connected;

            if (connected)
            {
                _lblStatus.Text = "Da ket noi - dang cho lenh";
                _lblStatus.ForeColor = Color.Green;
            }
            else
            {
                _lblStatus.Text = "Chua ket noi";
                _lblStatus.ForeColor = Color.DimGray;
                if (_lstOnline != null) _lstOnline.Items.Clear();
            }
        }

        #endregion

        #region Nhan va thuc thi lenh

        private void HandleCommand(string command)
        {
            if (string.IsNullOrEmpty(command)) return;

            int idx = command.IndexOf(':');
            string name = idx >= 0 ? command.Substring(0, idx) : command;
            string arg = idx >= 0 ? command.Substring(idx + 1) : string.Empty;

            switch (name)
            {
                case "RESTART":
                    AddLog("Nhan yeu cau KHOI DONG LAI may.");
                    SendText(MsgType.Log, "May dang khoi dong lai...");
                    Native.Restart();
                    break;

                case "SHUTDOWN":
                    AddLog("Nhan yeu cau TAT MAY.");
                    SendText(MsgType.Log, "May dang tat...");
                    Native.Shutdown();
                    break;

                case "MUTE":
                    Native.ToggleMute();
                    AddLog("Da bat/tat am thanh.");
                    SendText(MsgType.Log, "Da bat/tat am thanh.");
                    break;

                case "KEYLOG_START":
                    StartKeylog();
                    SendText(MsgType.Log, "Keylogger da BAT.");
                    break;

                case "KEYLOG_STOP":
                    StopKeylog();
                    SendText(MsgType.Log, "Keylogger da TAT.");
                    break;

                case "KEYLOG_GET":
                    SendText(MsgType.KeyLogFull, GetKeylogText());
                    break;

                case "KEYLOG_CLEAR":
                    ClearKeylog();
                    SendText(MsgType.Log, "Da xoa keylog.");
                    break;

                case "SCREEN_START":
                    StartScreen();
                    break;

                case "SCREEN_STOP":
                    StopScreen();
                    break;

                case "MOUSE_MOVE":
                    {
                        int x, y;
                        if (TryParsePoint(arg, out x, out y)) Native.MoveMouse(x, y);
                    }
                    break;

                case "MOUSE_DOWN":
                    {
                        int x, y;
                        bool right;
                        if (TryParseMouse(arg, out x, out y, out right)) Native.MouseDown(x, y, right);
                    }
                    break;

                case "MOUSE_UP":
                    {
                        int x, y;
                        bool right;
                        if (TryParseMouse(arg, out x, out y, out right)) Native.MouseUp(x, y, right);
                    }
                    break;

                case "MOUSE_CLICK":
                    {
                        int x, y;
                        bool right;
                        if (TryParseMouse(arg, out x, out y, out right)) Native.MouseClick(x, y, right);
                    }
                    break;

                case "KEYDOWN":
                    {
                        int vk;
                        if (int.TryParse(arg, out vk)) Native.KeyDown(vk);
                    }
                    break;

                case "KEYUP":
                    {
                        int vk;
                        if (int.TryParse(arg, out vk)) Native.KeyUp(vk);
                    }
                    break;

                case "SCROLL":
                    {
                        string[] parts = arg.Split(',');
                        int x, y, delta;
                        if (parts.Length == 3 &&
                            int.TryParse(parts[0], out x) &&
                            int.TryParse(parts[1], out y) &&
                            int.TryParse(parts[2], out delta))
                        {
                            Native.MouseWheel(x, y, delta);
                        }
                    }
                    break;

                case "CALC":
                    HandleCalc(arg);
                    break;

                case "CHECK":
                    HandleCheck(arg);
                    break;

                case "FILE_IN":
                    HandleFileIncomingInfo(arg);
                    break;
            }
        }

        #endregion

        #region Keylog

        private void StartKeylog()
        {
            if (_keyLogger.IsRunning) return;

            _keyLogger.Start();
            AddLog("Keylogger da BAT.");
        }

        private void StopKeylog()
        {
            if (!_keyLogger.IsRunning) return;

            _keyLogger.Stop();
            AddLog("Keylogger da TAT.");
        }

        private void ClearKeylog()
        {
            lock (_keylogBuffer)
            {
                _keylogBuffer.Clear();
            }

            if (InvokeRequired) SafeBeginInvoke(() => _txtKeylog.Clear());
            else _txtKeylog.Clear();
        }

        private string GetKeylogText()
        {
            lock (_keylogBuffer)
            {
                return _keylogBuffer.ToString();
            }
        }

        private void OnKeyPressed(string text)
        {
            lock (_keylogBuffer)
            {
                _keylogBuffer.Append(text);
            }

            if (!IsDisposed)
            {
                if (InvokeRequired) SafeBeginInvoke(() => AppendKeylog(text));
                else AppendKeylog(text);
            }

            SendText(MsgType.KeyLog, text);
        }

        private void AppendKeylog(string text)
        {
            if (_txtKeylog.IsDisposed) return;
            _txtKeylog.AppendText(text);
        }

        private void ReplaceKeylog(string text)
        {
            if (_txtKeylog.IsDisposed) return;
            _txtKeylog.Text = text ?? string.Empty;
        }

        #endregion

        #region Man hinh

        private void StartScreen()
        {
            if (_screenRunning) return;

            _screenRunning = true;

            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            SendText(MsgType.Info, bounds.Width + "x" + bounds.Height);

            _screenThread = new Thread(ScreenLoop)
            {
                IsBackground = true,
                Name = "ScreenStream"
            };
            _screenThread.Start();

            AddLog("Bat dau gui man hinh toi server (" + bounds.Width + "x" + bounds.Height + ").");
        }

        private void StopScreen()
        {
            if (!_screenRunning) return;

            _screenRunning = false;
            AddLog("Dung gui man hinh toi server.");
        }

        private void ScreenLoop()
        {
            ImageCodecInfo jpeg = GetJpegEncoder();
            EncoderParameters parameters = new EncoderParameters(1);
            parameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 45L);

            try
            {
                while (_screenRunning && _connected)
                {
                    Rectangle bounds = Screen.PrimaryScreen.Bounds;

                    using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format24bppRgb))
                    {
                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bounds.Size, CopyPixelOperation.SourceCopy);
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            bitmap.Save(ms, jpeg, parameters);
                            SendPacket(MsgType.Screen, ms.ToArray());
                        }
                    }

                    Thread.Sleep(80); // ~12 khung hinh / giay
                }
            }
            catch
            {
                _screenRunning = false;
            }
            finally
            {
                parameters.Dispose();
            }
        }

        private static ImageCodecInfo GetJpegEncoder()
        {
            foreach (ImageCodecInfo codec in ImageCodecInfo.GetImageEncoders())
            {
                if (codec.FormatID == ImageFormat.Jpeg.Guid) return codec;
            }

            return null;
        }

        #endregion

        #region Tinh toan

        private void HandleCalc(string arg)
        {
            string[] parts = arg.Split(':');
            if (parts.Length != 3)
            {
                SendText(MsgType.Calc, "CALC|" + "Loi: du lieu phep toan khong hop le.");
                return;
            }

            double a, b;
            if (!TryParseNumber(parts[0], out a) || !TryParseNumber(parts[2], out b))
            {
                string msg = "Loi: '" + parts[0] + "' hoac '" + parts[2] + "' khong phai so.";
                SendText(MsgType.Calc, "CALC|" + msg);
                return;
            }

            string op = parts[1].Trim();
            string result;

            switch (op)
            {
                case "+":
                    result = FormatNumber(a + b);
                    break;
                case "-":
                    result = FormatNumber(a - b);
                    break;
                case "*":
                    result = FormatNumber(a * b);
                    break;
                case "/":
                    if (b == 0)
                    {
                        result = "Loi: khong the chia cho 0.";
                        SendText(MsgType.Calc, "CALC|" + result);
                        return;
                    }
                    result = FormatNumber(a / b);
                    break;
                default:
                    result = "Loi: phep toan '" + op + "' khong duoc ho tro.";
                    SendText(MsgType.Calc, "CALC|" + result);
                    return;
            }

            string line = FormatNumber(a) + " " + op + " " + FormatNumber(b) + " = " + result;
            SendText(MsgType.Calc, "CALC|" + line);
        }

        private void HandleCheck(string arg)
        {
            long n;
            if (!long.TryParse(arg.Trim(), out n))
            {
                string err = "Loi: '" + arg + "' khong phai so nguyen.";
                SendText(MsgType.Calc, "CHECK|" + err);
                return;
            }

            string parity = (n % 2 == 0) ? "so chan" : "so le";
            string prime = IsPrime(n) ? "la so nguyen to" : "khong phai so nguyen to";
            string line = n + " la " + parity + " va " + prime + ".";

            SendText(MsgType.Calc, "CHECK|" + line);
        }

        private static bool TryParseNumber(string text, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string s = text.Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static string FormatNumber(double value)
        {
            return value.ToString("0.##########", CultureInfo.InvariantCulture);
        }

        private static bool IsPrime(long n)
        {
            if (n < 2) return false;
            if (n % 2 == 0) return n == 2;
            if (n % 3 == 0) return n == 3;

            for (long i = 5; i * i <= n; i += 6)
            {
                if (n % i == 0 || n % (i + 2) == 0) return false;
            }

            return true;
        }

        #endregion

        #region Chat / File (giu nguyen TH2)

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

        private void SendChatMessage()
        {
            if (!_connected)
            {
                AddLog("Chua ket noi toi may chu.");
                return;
            }

            string message = _txtChatInput.Text.Trim();
            if (message.Length == 0) return;

            string target = _lstOnline.SelectedItem as string;
            string myName = SanitizeName(_txtName.Text);

            if (string.IsNullOrEmpty(target) || target == "[Tat ca]")
            {
                SendCommand("CHAT:" + message);
            }
            else if (target == "[Server]")
            {
                SendCommand("CHATSRV:" + message);
                AppendChatLine("Toi -> Server: " + message);
            }
            else if (string.Equals(target, myName, StringComparison.OrdinalIgnoreCase))
            {
                AppendChatLine("Khong the gui tin nhan cho chinh minh.");
                return;
            }
            else
            {
                SendCommand("CHATTO:" + target + ":" + message);
                AppendChatLine("Toi -> " + target + " (rieng): " + message);
            }

            _txtChatInput.Clear();
            _txtChatInput.Focus();
        }

        private void AppendChatLine(string line)
        {
            string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + line + Environment.NewLine;

            if (IsDisposed) return;
            if (InvokeRequired) SafeBeginInvoke(() => AppendChatUi(entry));
            else AppendChatUi(entry);
        }

        private void AppendPrivateChat(string text)
        {
            string line = text ?? string.Empty;
            int bar = line.IndexOf('|');
            if (bar >= 0)
            {
                line = line.Substring(0, bar) + " (rieng): " + line.Substring(bar + 1);
            }

            AppendChatLine(line);
        }

        private void AppendChat(string text)
        {
            string line = text ?? string.Empty;
            int bar = line.IndexOf('|');
            if (bar >= 0)
            {
                line = line.Substring(0, bar) + ": " + line.Substring(bar + 1);
            }

            string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + line + Environment.NewLine;

            if (IsDisposed) return;
            if (InvokeRequired) SafeBeginInvoke(() => AppendChatUi(entry));
            else AppendChatUi(entry);
        }

        private void AppendChatUi(string entry)
        {
            if (_txtChatView.IsDisposed) return;
            _txtChatView.AppendText(entry);
        }

        private void HandleUserList(string text)
        {
            string[] names = string.IsNullOrEmpty(text)
                ? new string[0]
                : text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);

            if (IsDisposed) return;

            SafeBeginInvoke(() =>
            {
                if (_lstOnline.IsDisposed) return;

                string selected = _lstOnline.SelectedItem as string;

                _lstOnline.BeginUpdate();
                _lstOnline.Items.Clear();
                _lstOnline.Items.Add("[Tat ca]");
                _lstOnline.Items.Add("[Server]");
                foreach (string name in names) _lstOnline.Items.Add(name);
                _lstOnline.EndUpdate();

                if (selected != null && _lstOnline.Items.Contains(selected))
                    _lstOnline.SelectedItem = selected;
                else if (_lstOnline.Items.Count > 0)
                    _lstOnline.SelectedIndex = 0;
            });
        }

        private void HandleFileIncomingInfo(string arg)
        {
            string[] parts = arg.Split(new[] { ':' }, 3);
            if (parts.Length == 3)
            {
                _pendingFileSender = parts[0];
                _pendingFileName = parts[1];
                long.TryParse(parts[2], out _pendingFileSize);
                AppendChat("[HE THONG] " + parts[0] + " dang gui file '" + parts[1] + "'...");
            }
        }

        private void HandleIncomingFile(byte[] data)
        {
            string sender = _pendingFileSender;
            string fileName = _pendingFileName;

            _pendingFileSender = null;
            _pendingFileName = null;
            _pendingFileSize = 0;

            if (string.IsNullOrEmpty(fileName)) return;

            try
            {
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Received");
                Directory.CreateDirectory(dir);

                string safeName = Path.GetFileName(fileName);
                string path = Path.Combine(dir, DateTime.Now.ToString("yyyyMMdd_HHmmss_") + safeName);
                File.WriteAllBytes(path, data);

                AppendChat("[HE THONG] Da nhan file '" + safeName + "' (" + data.Length +
                           " bytes) tu " + sender + ". Luu tai: " + path);
                AddLog("Da luu file nhan duoc: " + path);
            }
            catch (Exception ex)
            {
                AppendChat("[LOI] Khong luu duoc file: " + ex.Message);
            }
        }

        private void SendFileToTarget()
        {
            if (!_connected)
            {
                AddLog("Chua ket noi toi may chu.");
                return;
            }

            string target = _lstOnline.SelectedItem as string;
            string myName = SanitizeName(_txtName.Text);

            if (string.IsNullOrEmpty(target) || target == "[Tat ca]")
            {
                target = "ALL";
            }
            else if (target == "[Server]")
            {
                MessageBox.Show("Chi gui file cho client khac, khong gui cho Server.", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (string.Equals(target, myName, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Khong the gui file cho chinh minh.", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Chon file de gui";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                FileInfo info;
                try
                {
                    info = new FileInfo(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Khong doc duoc file: " + ex.Message, "Loi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (info.Length > 50L * 1024 * 1024)
                {
                    MessageBox.Show("File qua lon (toi da 50 MB).", "Thong bao",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                byte[] data;
                try
                {
                    data = File.ReadAllBytes(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Khong doc duoc file: " + ex.Message, "Loi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Socket socket = _socket;
                if (socket == null) return;

                string fileName = Path.GetFileName(dialog.FileName);

                lock (_sendLock)
                {
                    try
                    {
                        NetProtocol.SendText(socket, MsgType.Command,
                            "FILE:" + target + ":" + fileName + ":" + data.Length);
                        NetProtocol.Send(socket, MsgType.File, data);
                    }
                    catch (Exception ex)
                    {
                        AddLog("Gui file that bai: " + ex.Message);
                        return;
                    }
                }

                AppendChat("[HE THONG] Da gui file '" + fileName + "' (" + data.Length +
                           " bytes) toi " + target + ".");
                AddLog("Da gui file '" + fileName + "' toi " + target + ".");
            }
        }

        #endregion

        #region Ho tro gui / nhat ky

        private void SendCommand(string command)
        {
            SendText(MsgType.Command, command);
        }

        private void SendText(byte type, string text)
        {
            SendPacket(type, Encoding.UTF8.GetBytes(text ?? string.Empty));
        }

        private void SendPacket(byte type, byte[] data)
        {
            if (!_connected) return;

            Socket socket = _socket;
            if (socket == null) return;

            lock (_sendLock)
            {
                try
                {
                    NetProtocol.Send(socket, type, data);
                }
                catch
                {
                    // ignore
                }
            }
        }

        private void AddLog(string message)
        {
            string line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + Environment.NewLine;

            if (IsDisposed) return;

            if (InvokeRequired) SafeBeginInvoke(() => AppendLog(line));
            else AppendLog(line);
        }

        private void SafeBeginInvoke(Action action)
        {
            try
            {
                if (!IsHandleCreated) return;
                BeginInvoke(action);
            }
            catch
            {
                // form dang dong
            }
        }

        private void AppendLog(string line)
        {
            if (_txtLog.IsDisposed) return;
            _txtLog.AppendText(line);
        }

        private static bool TryParsePoint(string arg, out int x, out int y)
        {
            x = y = 0;
            string[] parts = arg.Split(',');
            return parts.Length == 2 && int.TryParse(parts[0], out x) && int.TryParse(parts[1], out y);
        }

        private static bool TryParseMouse(string arg, out int x, out int y, out bool right)
        {
            x = y = 0;
            right = false;
            string[] parts = arg.Split(',');
            if (parts.Length < 2 || !int.TryParse(parts[0], out x) || !int.TryParse(parts[1], out y))
                return false;

            if (parts.Length >= 3)
            {
                right = parts[2].Equals("R", StringComparison.OrdinalIgnoreCase) ||
                        parts[2].Equals("Right", StringComparison.OrdinalIgnoreCase);
            }

            return true;
        }

        #endregion
    }
}
