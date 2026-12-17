using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RemoteControl.Server
{
    /// <summary>
    /// Chuong trinh phia may dieu khien. Lang nghe Client (may bi dieu khien)
    /// ket noi, chon mot client de dieu khien va giu nguyen chuc nang chat TH2.
    /// </summary>
    public partial class ServerForm : Form
    {
        private TcpListener _listener;
        private Thread _acceptThread;
        private volatile bool _running;

        private readonly List<ServerSession> _sessions = new List<ServerSession>();
        private readonly object _sessionsLock = new object();
        private ServerSession _selected;
        private bool _refreshingList;

        private int _remoteWidth;
        private int _remoteHeight;
        private volatile bool _screenActive;
        private DateTime _lastMoveSent = DateTime.MinValue;
        private int _screenPending;

        public ServerForm()
        {
            InitializeComponent();

            _btnStart.Click += (s, e) => StartServer();
            _btnStop.Click += (s, e) => StopServer();

            _lstClients.SelectedIndexChanged += (s, e) =>
            {
                if (_refreshingList) return;
                ApplySelection(_lstClients.SelectedItem as ServerSession);
            };

            _btnRestart.Click += (s, e) => ConfirmAndSendTarget("Khoi dong lai may client?", "RESTART");
            _btnShutdown.Click += (s, e) => ConfirmAndSendTarget("Tat may client?", "SHUTDOWN");
            _btnMute.Click += (s, e) => SendToSelected("MUTE");

            _btnKlStart.Click += (s, e) => SendToSelected("KEYLOG_START");
            _btnKlStop.Click += (s, e) => SendToSelected("KEYLOG_STOP");
            _btnKlGet.Click += (s, e) => SendToSelected("KEYLOG_GET");
            _btnKlClear.Click += (s, e) =>
            {
                _txtKeylog.Clear();
                SendToSelected("KEYLOG_CLEAR");
            };

            _btnScreenStart.Click += (s, e) => StartScreen();
            _btnScreenStop.Click += (s, e) => StopScreen();

            _picRemote.MouseMove += PicRemote_MouseMove;
            _picRemote.MouseDown += PicRemote_MouseDown;
            _picRemote.MouseUp += PicRemote_MouseUp;
            _picRemote.MouseWheel += PicRemote_MouseWheel;

            btnCalc.Click += (s, e) => SendCalc();
            btnCheck.Click += (s, e) => SendCheck();

            _txtChatInput.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    SendServerChat();
                }
            };
            _btnChatSend.Click += (s, e) => SendServerChat();
            _btnSendFile.Click += (s, e) => SendFileToServer();

            KeyPreview = true;
            KeyDown += Form_KeyDown;
            KeyUp += Form_KeyUp;

            FormClosing += (s, e) => StopServer();
        }

        #region Server / ket noi

        private void StartServer()
        {
            if (_running) return;

            int port;
            if (!int.TryParse(_txtPort.Text.Trim(), out port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Cong khong hop le (1 - 65535).", "Loi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
                _running = true;

                _acceptThread = new Thread(AcceptLoop)
                {
                    IsBackground = true,
                    Name = "AcceptLoop"
                };
                _acceptThread.Start();

                _btnStart.Enabled = false;
                _btnStop.Enabled = true;
                _txtPort.Enabled = false;
                _lblStatus.Text = "Dang lang nghe tren cong " + port + " ...";
                _lblStatus.ForeColor = Color.Green;
                Log("Server (may dieu khien) da khoi dong. Cong: " + port);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Khong the khoi dong server: " + ex.Message, "Loi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopServer()
        {
            if (!_running)
            {
                return;
            }

            _running = false;
            StopScreen();

            try { _listener?.Stop(); } catch { }
            _listener = null;

            List<ServerSession> snapshot;
            lock (_sessionsLock)
            {
                snapshot = new List<ServerSession>(_sessions);
                _sessions.Clear();
            }

            foreach (ServerSession session in snapshot)
            {
                try { session.Close(); } catch { }
            }

            _selected = null;

            if (!IsDisposed)
            {
                if (InvokeRequired) SafeBeginInvoke(UpdateStoppedUi);
                else UpdateStoppedUi();
            }

            Log("Server da dung.");
        }

        private void UpdateStoppedUi()
        {
            _btnStart.Enabled = true;
            _btnStop.Enabled = false;
            _txtPort.Enabled = true;
            _lblStatus.Text = "Da dung";
            _lblStatus.ForeColor = Color.DimGray;

            _refreshingList = true;
            _lstClients.Items.Clear();
            _refreshingList = false;

            _lstOnline.Items.Clear();
            _lblTarget.Text = "Chua chon client";
            _picRemote.Image?.Dispose();
            _picRemote.Image = null;
            _lblResolution.Text = "Do phan giai: -";
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                try
                {
                    TcpListener listener = _listener;
                    if (listener == null) break;

                    Socket socket = listener.AcceptSocket();
                    ServerSession session = new ServerSession(socket, this);

                    lock (_sessionsLock)
                    {
                        _sessions.Add(session);
                    }

                    Log("Client ket noi: " + session.RemoteEndPoint());
                    session.Start();
                    SafeBeginInvoke(RefreshClientList);
                }
                catch
                {
                    if (!_running) break;
                }
            }
        }

        private void RefreshClientList()
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                SafeBeginInvoke(RefreshClientList);
                return;
            }

            ServerSession keep = _selected;
            ServerSession[] snapshot;
            lock (_sessionsLock)
            {
                snapshot = _sessions.ToArray();
            }

            _refreshingList = true;
            _lstClients.BeginUpdate();
            _lstClients.Items.Clear();
            foreach (ServerSession session in snapshot) _lstClients.Items.Add(session);
            _lstClients.EndUpdate();

            int index = -1;
            if (keep != null) index = _lstClients.Items.IndexOf(keep);
            if (index < 0 && _lstClients.Items.Count > 0) index = 0;

            _lstClients.SelectedIndex = index;
            _refreshingList = false;

            ServerSession newSelected = index >= 0 ? (ServerSession)_lstClients.Items[index] : null;
            ApplySelection(newSelected);
        }

        private void ApplySelection(ServerSession now)
        {
            if (ReferenceEquals(_selected, now))
            {
                _lblTarget.Text = now == null ? "Chua chon client" : ("Dang dieu khien: " + now.DisplayName);
                return;
            }

            if (_selected != null && _screenActive)
            {
                _selected.SendText(MsgType.Command, "SCREEN_STOP");
            }

            _screenActive = false;
            _remoteWidth = 0;
            _remoteHeight = 0;
            _btnScreenStart.Enabled = true;
            _btnScreenStop.Enabled = false;
            if (_picRemote.Image != null)
            {
                _picRemote.Image.Dispose();
                _picRemote.Image = null;
            }
            _lblResolution.Text = "Do phan giai: -";

            _selected = now;
            _lblTarget.Text = now == null ? "Chua chon client" : ("Dang dieu khien: " + now.DisplayName);
        }

        private void SendToSelected(string command)
        {
            ServerSession session = _selected;
            if (session == null)
            {
                MessageBox.Show("Hay chon mot client de dieu khien.", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            session.SendText(MsgType.Command, command);
        }

        private void SendToSelectedNoWarn(string command)
        {
            ServerSession session = _selected;
            if (session == null) return;

            session.SendText(MsgType.Command, command);
        }

        private void ConfirmAndSendTarget(string question, string command)
        {
            if (_selected == null)
            {
                MessageBox.Show("Hay chon mot client de dieu khien.", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(question, "Xac nhan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes) SendToSelected(command);
        }

        #endregion

        #region Man hinh tu xa

        private void StartScreen()
        {
            if (_selected == null)
            {
                MessageBox.Show("Hay chon mot client de xem man hinh.", "Thong bao",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _screenActive = true;
            _btnScreenStart.Enabled = false;
            _btnScreenStop.Enabled = true;
            SendToSelectedNoWarn("SCREEN_START");
            Log("Bat dau xem man hinh cua " + _selected.DisplayName + ".");
        }

        private void StopScreen()
        {
            _screenActive = false;

            if (IsDisposed) return;

            if (InvokeRequired)
            {
                SafeBeginInvoke(StopScreen);
                return;
            }

            _btnScreenStart.Enabled = true;
            _btnScreenStop.Enabled = false;

            if (_selected != null) _selected.SendText(MsgType.Command, "SCREEN_STOP");

            if (_picRemote.Image != null)
            {
                _picRemote.Image.Dispose();
                _picRemote.Image = null;
            }

            _lblResolution.Text = "Do phan giai: -";
        }

        private Point MapToRemote(Point point)
        {
            if (_remoteWidth <= 0 || _remoteHeight <= 0) return point;

            int w = _picRemote.ClientSize.Width;
            int h = _picRemote.ClientSize.Height;
            if (w <= 0 || h <= 0) return point;

            int x = (int)((long)point.X * _remoteWidth / w);
            int y = (int)((long)point.Y * _remoteHeight / h);

            if (x < 0) x = 0;
            if (y < 0) y = 0;
            if (x >= _remoteWidth) x = _remoteWidth - 1;
            if (y >= _remoteHeight) y = _remoteHeight - 1;

            return new Point(x, y);
        }

        private void PicRemote_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_screenActive) return;

            DateTime now = DateTime.UtcNow;
            if ((now - _lastMoveSent).TotalMilliseconds < 25) return;
            _lastMoveSent = now;

            Point p = MapToRemote(e.Location);
            SendToSelectedNoWarn("MOUSE_MOVE:" + p.X + "," + p.Y);
        }

        private void PicRemote_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_screenActive) return;

            Point p = MapToRemote(e.Location);
            string button = e.Button == MouseButtons.Right ? "R" : "L";
            SendToSelectedNoWarn("MOUSE_DOWN:" + p.X + "," + p.Y + "," + button);
        }

        private void PicRemote_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_screenActive) return;

            Point p = MapToRemote(e.Location);
            string button = e.Button == MouseButtons.Right ? "R" : "L";
            SendToSelectedNoWarn("MOUSE_UP:" + p.X + "," + p.Y + "," + button);
        }

        private void PicRemote_MouseWheel(object sender, MouseEventArgs e)
        {
            if (!_screenActive) return;

            Point p = MapToRemote(e.Location);
            SendToSelectedNoWarn("SCROLL:" + p.X + "," + p.Y + "," + e.Delta);
        }

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_screenActive || _tabs.SelectedTab != _pageScreen) return;

            SendToSelectedNoWarn("KEYDOWN:" + e.KeyValue);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void Form_KeyUp(object sender, KeyEventArgs e)
        {
            if (!_screenActive || _tabs.SelectedTab != _pageScreen) return;

            SendToSelectedNoWarn("KEYUP:" + e.KeyValue);
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        #endregion

        #region Tinh toan

        private void SendCalc()
        {
            if (_selected == null)
            {
                _lblCalcResult.Text = "Chua chon client.";
                return;
            }

            string a = _txtCalcA.Text.Trim();
            string b = _txtCalcB.Text.Trim();
            string op = _cboOp.SelectedItem as string ?? "+";

            if (a.Length == 0 || b.Length == 0)
            {
                _lblCalcResult.Text = "Nhap day du a va b.";
                return;
            }

            SendToSelectedNoWarn("CALC:" + a + ":" + op + ":" + b);
            _lblCalcResult.Text = "Dang tinh...";
        }

        private void SendCheck()
        {
            if (_selected == null)
            {
                _lblCheckResult.Text = "Chua chon client.";
                return;
            }

            string n = _txtCheckN.Text.Trim();
            if (n.Length == 0)
            {
                _lblCheckResult.Text = "Nhap so nguyen n.";
                return;
            }

            SendToSelectedNoWarn("CHECK:" + n);
            _lblCheckResult.Text = "Dang kiem tra...";
        }

        #endregion

        #region Chat / File (giu nguyen TH2)

        private void SendServerChat()
        {
            string message = _txtChatInput.Text.Trim();
            if (message.Length == 0) return;

            string target = _lstOnline.SelectedItem as string;

            _txtChatInput.Clear();

            if (string.IsNullOrEmpty(target) || target == "[Tat ca]")
            {
                BroadcastChat("SERVER", message);
            }
            else
            {
                ServerSession session = FindSession(target);
                if (session == null)
                {
                    AppendChat("Khong tim thay client: " + target);
                }
                else
                {
                    session.SendText(MsgType.PrivateChat, "SERVER|" + message);
                    AppendChat("SERVER -> " + target + " (rieng): " + message);
                }
            }

            _txtChatInput.Focus();
        }

        private ServerSession FindSession(string name)
        {
            lock (_sessionsLock)
            {
                foreach (ServerSession session in _sessions)
                {
                    if (string.Equals(session.DisplayName, name, StringComparison.OrdinalIgnoreCase))
                        return session;
                }
            }

            return null;
        }

        private void SendFileToServer()
        {
            string target = _lstOnline.SelectedItem as string;
            if (string.IsNullOrEmpty(target) || target == "[Tat ca]") target = "ALL";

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

                string fileName = Path.GetFileName(dialog.FileName);
                ForwardFile("SERVER", target, fileName, data);
            }
        }

        public void BroadcastChat(string sender, string message)
        {
            string payload = sender + "|" + message;

            ServerSession[] snapshot;
            lock (_sessionsLock)
            {
                snapshot = _sessions.ToArray();
            }

            foreach (ServerSession session in snapshot)
            {
                session.SendText(MsgType.Chat, payload);
            }

            AppendChat(sender + ": " + message);
        }

        public void BroadcastUserList()
        {
            ServerSession[] snapshot;
            string[] names;

            lock (_sessionsLock)
            {
                snapshot = _sessions.ToArray();
                names = new string[snapshot.Length];
                for (int i = 0; i < snapshot.Length; i++) names[i] = snapshot[i].DisplayName;
            }

            string text = string.Join("\n", names);

            foreach (ServerSession session in snapshot)
            {
                session.SendText(MsgType.UserList, text);
            }

            string[] copy = names;
            SafeBeginInvoke(() =>
            {
                if (_lstOnline.IsDisposed) return;

                string selected = _lstOnline.SelectedItem as string;

                _lstOnline.BeginUpdate();
                _lstOnline.Items.Clear();
                _lstOnline.Items.Add("[Tat ca]");
                foreach (string name in copy) _lstOnline.Items.Add(name);
                _lstOnline.EndUpdate();

                if (selected != null && _lstOnline.Items.Contains(selected))
                    _lstOnline.SelectedItem = selected;
                else if (_lstOnline.Items.Count > 0)
                    _lstOnline.SelectedIndex = 0;
            });
        }

        public void ForwardFile(string senderName, string target, string fileName, byte[] data)
        {
            ServerSession[] snapshot;
            lock (_sessionsLock)
            {
                snapshot = _sessions.ToArray();
            }

            int count = 0;
            foreach (ServerSession session in snapshot)
            {
                bool match;
                if (string.Equals(target, "ALL", StringComparison.OrdinalIgnoreCase))
                {
                    match = !string.Equals(session.DisplayName, senderName, StringComparison.OrdinalIgnoreCase);
                }
                else
                {
                    match = string.Equals(session.DisplayName, target, StringComparison.OrdinalIgnoreCase);
                }

                if (!match) continue;

                session.SendText(MsgType.Command, "FILE_IN:" + senderName + ":" + fileName + ":" + data.Length);
                session.Send(MsgType.File, data);
                count++;
            }

            if (count == 0)
            {
                Log("Khong tim thay nguoi nhan file: " + target);
                AppendChat("[HE THONG] Khong tim thay nguoi nhan file: " + target);
                return;
            }

            string info = senderName + " da gui file '" + fileName + "' (" + data.Length +
                          " bytes) toi " + target + ".";
            Log(info);
            BroadcastChat("HE THONG", info);
        }

        #endregion

        #region Callback tu ServerSession

        public void OnSessionHello(ServerSession session)
        {
            Log("Client dat ten hien thi: " + session.DisplayName);
            SafeBeginInvoke(RefreshClientList);
            BroadcastUserList();
            BroadcastChat("HE THONG", session.DisplayName + " da tham gia phong chat.");
        }

        public void OnSessionChat(ServerSession session, string message)
        {
            BroadcastChat(session.DisplayName, message);
        }

        public void OnSessionPrivateChat(ServerSession session, string target, string message)
        {
            ServerSession targetSession = FindSession(target);

            if (targetSession == null)
            {
                session.SendText(MsgType.Log, "Khong tim thay client: " + target);
                AppendChat("Khong tim thay client: " + target);
                return;
            }

            targetSession.SendText(MsgType.PrivateChat, session.DisplayName + "|" + message);
            AppendChat(session.DisplayName + " -> " + target + " (rieng): " + message);
        }

        public void OnSessionChatToServer(ServerSession session, string message)
        {
            AppendChat(session.DisplayName + " -> Server (rieng): " + message);
        }

        public void OnSessionCalc(ServerSession session, string text)
        {
            string line = text ?? string.Empty;
            string display = line;
            string tag = string.Empty;

            int bar = line.IndexOf('|');
            if (bar >= 0)
            {
                tag = line.Substring(0, bar);
                display = line.Substring(bar + 1);
            }

            string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] [" +
                           session.DisplayName + "] " + display + Environment.NewLine;
            bool isCheck = tag.Equals("CHECK", StringComparison.OrdinalIgnoreCase);

            SafeBeginInvoke(() =>
            {
                if (_txtCalcHistory.IsDisposed) return;
                _txtCalcHistory.AppendText(entry);
                if (ReferenceEquals(session, _selected))
                {
                    if (isCheck) _lblCheckResult.Text = display;
                    else _lblCalcResult.Text = display;
                }
            });
        }

        public void OnSessionKeyLog(ServerSession session, string text)
        {
            SafeBeginInvoke(() =>
            {
                if (_txtKeylog.IsDisposed) return;
                if (!ReferenceEquals(session, _selected)) return;
                _txtKeylog.AppendText(text);
            });
        }

        public void OnSessionKeyLogFull(ServerSession session, string text)
        {
            SafeBeginInvoke(() =>
            {
                if (_txtKeylog.IsDisposed) return;
                if (!ReferenceEquals(session, _selected)) return;
                _txtKeylog.Text = text ?? string.Empty;
            });
        }

        public void OnSessionScreen(ServerSession session, byte[] data)
        {
            if (!_screenActive) return;
            if (!ReferenceEquals(session, _selected)) return;
            if (Interlocked.CompareExchange(ref _screenPending, 1, 0) != 0) return;

            Bitmap frame;
            try
            {
                using (MemoryStream ms = new MemoryStream(data))
                using (Image image = Image.FromStream(ms))
                {
                    frame = new Bitmap(image);
                }
            }
            catch
            {
                Interlocked.Exchange(ref _screenPending, 0);
                return;
            }

            if (IsDisposed)
            {
                frame.Dispose();
                Interlocked.Exchange(ref _screenPending, 0);
                return;
            }

            try
            {
                BeginInvoke((Action)(() =>
                {
                    if (!ReferenceEquals(session, _selected) || _picRemote.IsDisposed)
                    {
                        frame.Dispose();
                        Interlocked.Exchange(ref _screenPending, 0);
                        return;
                    }

                    Image old = _picRemote.Image;
                    _picRemote.Image = frame;
                    old?.Dispose();
                    Interlocked.Exchange(ref _screenPending, 0);
                }));
            }
            catch
            {
                frame.Dispose();
                Interlocked.Exchange(ref _screenPending, 0);
            }
        }

        public void OnSessionInfo(ServerSession session, string text)
        {
            string[] parts = text.Split('x');
            if (parts.Length != 2) return;

            int w, h;
            if (!int.TryParse(parts[0], out w) || !int.TryParse(parts[1], out h)) return;

            if (!ReferenceEquals(session, _selected)) return;

            _remoteWidth = w;
            _remoteHeight = h;

            SafeBeginInvoke(() =>
            {
                if (!ReferenceEquals(session, _selected)) return;
                _lblResolution.Text = "Do phan giai: " + w + " x " + h;
            });
        }

        public void OnSessionLog(ServerSession session, string text)
        {
            Log("[" + session.DisplayName + "] " + text);
        }

        public void RemoveSession(ServerSession session, string message)
        {
            string name = session.DisplayName;
            bool removed;
            lock (_sessionsLock)
            {
                removed = _sessions.Remove(session);
            }

            Log(message);

            if (removed)
            {
                SafeBeginInvoke(RefreshClientList);
                BroadcastUserList();
                BroadcastChat("HE THONG", name + " da roi phong chat.");
            }
        }

        #endregion

        #region Ho tro / nhat ky

        public void Log(string message)
        {
            string line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + Environment.NewLine;

            if (IsDisposed) return;

            if (InvokeRequired) SafeBeginInvoke(() => AppendLog(line));
            else AppendLog(line);
        }

        private void AppendChat(string line)
        {
            string entry = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + line + Environment.NewLine;

            if (IsDisposed) return;

            SafeBeginInvoke(() =>
            {
                if (_txtChatView.IsDisposed) return;
                _txtChatView.AppendText(entry);
            });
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

        #endregion
    }
}
