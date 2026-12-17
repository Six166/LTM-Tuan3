namespace RemoteControl.Server
{
    partial class ServerForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.Panel top;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox _txtPort;
        private System.Windows.Forms.Button _btnStart;
        private System.Windows.Forms.Button _btnStop;
        private System.Windows.Forms.Label _lblStatus;

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.GroupBox gbClients;
        private System.Windows.Forms.ListBox _lstClients;

        private System.Windows.Forms.TabControl _tabs;

        private System.Windows.Forms.TabPage pageControl;
        private System.Windows.Forms.FlowLayoutPanel flowControl;
        private System.Windows.Forms.Label _lblTarget;
        private System.Windows.Forms.Button _btnRestart;
        private System.Windows.Forms.Button _btnShutdown;
        private System.Windows.Forms.Button _btnMute;
        private System.Windows.Forms.Label noteControl;

        private System.Windows.Forms.TabPage pageKeylog;
        private System.Windows.Forms.TableLayoutPanel keylogLayout;
        private System.Windows.Forms.FlowLayoutPanel keylogTop;
        private System.Windows.Forms.Button _btnKlStart;
        private System.Windows.Forms.Button _btnKlStop;
        private System.Windows.Forms.Button _btnKlGet;
        private System.Windows.Forms.Button _btnKlClear;
        private System.Windows.Forms.TextBox _txtKeylog;

        private System.Windows.Forms.TabPage _pageScreen;
        private System.Windows.Forms.TableLayoutPanel screenLayout;
        private System.Windows.Forms.FlowLayoutPanel screenTop;
        private System.Windows.Forms.Button _btnScreenStart;
        private System.Windows.Forms.Button _btnScreenStop;
        private System.Windows.Forms.Label _lblResolution;
        private System.Windows.Forms.PictureBox _picRemote;

        private System.Windows.Forms.TabPage pageCalc;
        private System.Windows.Forms.TableLayoutPanel calcRoot;
        private System.Windows.Forms.TableLayoutPanel calcTop;
        private System.Windows.Forms.GroupBox gbBasic;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.TextBox _txtCalcA;
        private System.Windows.Forms.Label lblOp;
        private System.Windows.Forms.ComboBox _cboOp;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.TextBox _txtCalcB;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Label _lblCalcResult;
        private System.Windows.Forms.GroupBox gbCheck;
        private System.Windows.Forms.Label lblN;
        private System.Windows.Forms.TextBox _txtCheckN;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label _lblCheckResult;
        private System.Windows.Forms.GroupBox gbCalcHistory;
        private System.Windows.Forms.TextBox _txtCalcHistory;

        private System.Windows.Forms.TabPage pageChat;
        private System.Windows.Forms.TableLayoutPanel chatRoot;
        private System.Windows.Forms.GroupBox gbOnline;
        private System.Windows.Forms.ListBox _lstOnline;
        private System.Windows.Forms.TableLayoutPanel chatRight;
        private System.Windows.Forms.TextBox _txtChatView;
        private System.Windows.Forms.TableLayoutPanel chatInputRow;
        private System.Windows.Forms.TextBox _txtChatInput;
        private System.Windows.Forms.Button _btnChatSend;
        private System.Windows.Forms.Button _btnSendFile;

        private System.Windows.Forms.Panel logPanel;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.TextBox _txtLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.top = new System.Windows.Forms.Panel();
            this.lblPort = new System.Windows.Forms.Label();
            this._txtPort = new System.Windows.Forms.TextBox();
            this._btnStart = new System.Windows.Forms.Button();
            this._btnStop = new System.Windows.Forms.Button();
            this._lblStatus = new System.Windows.Forms.Label();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.gbClients = new System.Windows.Forms.GroupBox();
            this._lstClients = new System.Windows.Forms.ListBox();
            this._tabs = new System.Windows.Forms.TabControl();
            this.pageControl = new System.Windows.Forms.TabPage();
            this.flowControl = new System.Windows.Forms.FlowLayoutPanel();
            this._lblTarget = new System.Windows.Forms.Label();
            this._btnRestart = new System.Windows.Forms.Button();
            this._btnShutdown = new System.Windows.Forms.Button();
            this._btnMute = new System.Windows.Forms.Button();
            this.noteControl = new System.Windows.Forms.Label();
            this.pageKeylog = new System.Windows.Forms.TabPage();
            this.keylogLayout = new System.Windows.Forms.TableLayoutPanel();
            this.keylogTop = new System.Windows.Forms.FlowLayoutPanel();
            this._btnKlStart = new System.Windows.Forms.Button();
            this._btnKlStop = new System.Windows.Forms.Button();
            this._btnKlGet = new System.Windows.Forms.Button();
            this._btnKlClear = new System.Windows.Forms.Button();
            this._txtKeylog = new System.Windows.Forms.TextBox();
            this._pageScreen = new System.Windows.Forms.TabPage();
            this.screenLayout = new System.Windows.Forms.TableLayoutPanel();
            this.screenTop = new System.Windows.Forms.FlowLayoutPanel();
            this._btnScreenStart = new System.Windows.Forms.Button();
            this._btnScreenStop = new System.Windows.Forms.Button();
            this._lblResolution = new System.Windows.Forms.Label();
            this._picRemote = new System.Windows.Forms.PictureBox();
            this.pageCalc = new System.Windows.Forms.TabPage();
            this.calcRoot = new System.Windows.Forms.TableLayoutPanel();
            this.calcTop = new System.Windows.Forms.TableLayoutPanel();
            this.gbBasic = new System.Windows.Forms.GroupBox();
            this.lblA = new System.Windows.Forms.Label();
            this._txtCalcA = new System.Windows.Forms.TextBox();
            this.lblOp = new System.Windows.Forms.Label();
            this._cboOp = new System.Windows.Forms.ComboBox();
            this.lblB = new System.Windows.Forms.Label();
            this._txtCalcB = new System.Windows.Forms.TextBox();
            this.btnCalc = new System.Windows.Forms.Button();
            this._lblCalcResult = new System.Windows.Forms.Label();
            this.gbCheck = new System.Windows.Forms.GroupBox();
            this.lblN = new System.Windows.Forms.Label();
            this._txtCheckN = new System.Windows.Forms.TextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this._lblCheckResult = new System.Windows.Forms.Label();
            this.gbCalcHistory = new System.Windows.Forms.GroupBox();
            this._txtCalcHistory = new System.Windows.Forms.TextBox();
            this.pageChat = new System.Windows.Forms.TabPage();
            this.chatRoot = new System.Windows.Forms.TableLayoutPanel();
            this.gbOnline = new System.Windows.Forms.GroupBox();
            this._lstOnline = new System.Windows.Forms.ListBox();
            this.chatRight = new System.Windows.Forms.TableLayoutPanel();
            this._txtChatView = new System.Windows.Forms.TextBox();
            this.chatInputRow = new System.Windows.Forms.TableLayoutPanel();
            this._txtChatInput = new System.Windows.Forms.TextBox();
            this._btnChatSend = new System.Windows.Forms.Button();
            this._btnSendFile = new System.Windows.Forms.Button();
            this.logPanel = new System.Windows.Forms.Panel();
            this.lblLog = new System.Windows.Forms.Label();
            this._txtLog = new System.Windows.Forms.TextBox();
            this.root.SuspendLayout();
            this.top.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.gbClients.SuspendLayout();
            this._tabs.SuspendLayout();
            this.pageControl.SuspendLayout();
            this.flowControl.SuspendLayout();
            this.pageKeylog.SuspendLayout();
            this.keylogLayout.SuspendLayout();
            this.keylogTop.SuspendLayout();
            this._pageScreen.SuspendLayout();
            this.screenLayout.SuspendLayout();
            this.screenTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picRemote)).BeginInit();
            this.pageCalc.SuspendLayout();
            this.calcRoot.SuspendLayout();
            this.calcTop.SuspendLayout();
            this.gbBasic.SuspendLayout();
            this.gbCheck.SuspendLayout();
            this.gbCalcHistory.SuspendLayout();
            this.pageChat.SuspendLayout();
            this.chatRoot.SuspendLayout();
            this.gbOnline.SuspendLayout();
            this.chatRight.SuspendLayout();
            this.chatInputRow.SuspendLayout();
            this.logPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // root
            //
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Controls.Add(this.top, 0, 0);
            this.root.Controls.Add(this.mainLayout, 0, 1);
            this.root.Controls.Add(this.logPanel, 0, 2);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.RowCount = 3;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            //
            // top
            //
            this.top.Dock = System.Windows.Forms.DockStyle.Fill;
            this.top.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.top.Controls.Add(this.lblPort);
            this.top.Controls.Add(this._txtPort);
            this.top.Controls.Add(this._btnStart);
            this.top.Controls.Add(this._btnStop);
            this.top.Controls.Add(this._lblStatus);
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(12, 16);
            this.lblPort.Text = "Cong:";
            //
            // _txtPort
            //
            this._txtPort.Location = new System.Drawing.Point(58, 12);
            this._txtPort.Text = "8888";
            this._txtPort.Width = 80;
            //
            // _btnStart
            //
            this._btnStart.Location = new System.Drawing.Point(150, 10);
            this._btnStart.Size = new System.Drawing.Size(100, 30);
            this._btnStart.Text = "Bat dau";
            //
            // _btnStop
            //
            this._btnStop.Enabled = false;
            this._btnStop.Location = new System.Drawing.Point(258, 10);
            this._btnStop.Size = new System.Drawing.Size(90, 30);
            this._btnStop.Text = "Dung";
            //
            // _lblStatus
            //
            this._lblStatus.AutoSize = true;
            this._lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this._lblStatus.Location = new System.Drawing.Point(360, 16);
            this._lblStatus.Text = "Chua khoi dong";
            //
            // mainLayout
            //
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.gbClients, 0, 0);
            this.mainLayout.Controls.Add(this._tabs, 1, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // gbClients
            //
            this.gbClients.Controls.Add(this._lstClients);
            this.gbClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbClients.Text = "Client dang ket noi";
            //
            // _lstClients
            //
            this._lstClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lstClients.IntegralHeight = false;
            //
            // _tabs
            //
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.Controls.Add(this.pageControl);
            this._tabs.Controls.Add(this.pageKeylog);
            this._tabs.Controls.Add(this._pageScreen);
            this._tabs.Controls.Add(this.pageCalc);
            this._tabs.Controls.Add(this.pageChat);
            //
            // pageControl
            //
            this.pageControl.Controls.Add(this.flowControl);
            this.pageControl.Text = "Dieu khien may";
            //
            // flowControl
            //
            this.flowControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowControl.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowControl.Padding = new System.Windows.Forms.Padding(15);
            this.flowControl.WrapContents = false;
            this.flowControl.Controls.Add(this._lblTarget);
            this.flowControl.Controls.Add(this._btnRestart);
            this.flowControl.Controls.Add(this._btnShutdown);
            this.flowControl.Controls.Add(this._btnMute);
            this.flowControl.Controls.Add(this.noteControl);
            //
            // _lblTarget
            //
            this._lblTarget.AutoSize = true;
            this._lblTarget.ForeColor = System.Drawing.Color.RoyalBlue;
            this._lblTarget.Margin = new System.Windows.Forms.Padding(3, 3, 3, 12);
            this._lblTarget.Text = "Chua chon client";
            //
            // _btnRestart
            //
            this._btnRestart.Size = new System.Drawing.Size(240, 42);
            this._btnRestart.Text = "Khoi dong lai may client";
            //
            // _btnShutdown
            //
            this._btnShutdown.Size = new System.Drawing.Size(240, 42);
            this._btnShutdown.Text = "Tat may client";
            //
            // _btnMute
            //
            this._btnMute.Size = new System.Drawing.Size(240, 42);
            this._btnMute.Text = "Bat / Tat am thanh";
            //
            // noteControl
            //
            this.noteControl.AutoSize = true;
            this.noteControl.ForeColor = System.Drawing.Color.DimGray;
            this.noteControl.Margin = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.noteControl.MaximumSize = new System.Drawing.Size(500, 0);
            this.noteControl.Text = "Chon mot client trong danh sach ben trai de dieu khien. Cac lenh chi gui toi client dang chon.";
            //
            // pageKeylog
            //
            this.pageKeylog.Controls.Add(this.keylogLayout);
            this.pageKeylog.Text = "Keylog";
            //
            // keylogLayout
            //
            this.keylogLayout.ColumnCount = 1;
            this.keylogLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.keylogLayout.Controls.Add(this.keylogTop, 0, 0);
            this.keylogLayout.Controls.Add(this._txtKeylog, 0, 1);
            this.keylogLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.keylogLayout.RowCount = 2;
            this.keylogLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.keylogLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // keylogTop
            //
            this.keylogTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.keylogTop.Padding = new System.Windows.Forms.Padding(6);
            this.keylogTop.Controls.Add(this._btnKlStart);
            this.keylogTop.Controls.Add(this._btnKlStop);
            this.keylogTop.Controls.Add(this._btnKlGet);
            this.keylogTop.Controls.Add(this._btnKlClear);
            //
            // _btnKlStart
            //
            this._btnKlStart.Size = new System.Drawing.Size(100, 30);
            this._btnKlStart.Text = "Bat keylog";
            //
            // _btnKlStop
            //
            this._btnKlStop.Size = new System.Drawing.Size(100, 30);
            this._btnKlStop.Text = "Tat keylog";
            //
            // _btnKlGet
            //
            this._btnKlGet.Size = new System.Drawing.Size(100, 30);
            this._btnKlGet.Text = "Tai keylog";
            //
            // _btnKlClear
            //
            this._btnKlClear.Size = new System.Drawing.Size(80, 30);
            this._btnKlClear.Text = "Xoa";
            //
            // _txtKeylog
            //
            this._txtKeylog.BackColor = System.Drawing.Color.White;
            this._txtKeylog.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtKeylog.Font = new System.Drawing.Font("Consolas", 9F);
            this._txtKeylog.Multiline = true;
            this._txtKeylog.ReadOnly = true;
            this._txtKeylog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // _pageScreen
            //
            this._pageScreen.Controls.Add(this.screenLayout);
            this._pageScreen.Text = "Man hinh tu xa";
            //
            // screenLayout
            //
            this.screenLayout.ColumnCount = 1;
            this.screenLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.screenLayout.Controls.Add(this.screenTop, 0, 0);
            this.screenLayout.Controls.Add(this._picRemote, 0, 1);
            this.screenLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.screenLayout.RowCount = 2;
            this.screenLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.screenLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // screenTop
            //
            this.screenTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.screenTop.Padding = new System.Windows.Forms.Padding(6);
            this.screenTop.Controls.Add(this._btnScreenStart);
            this.screenTop.Controls.Add(this._btnScreenStop);
            this.screenTop.Controls.Add(this._lblResolution);
            //
            // _btnScreenStart
            //
            this._btnScreenStart.Size = new System.Drawing.Size(110, 30);
            this._btnScreenStart.Text = "Bat dau xem";
            //
            // _btnScreenStop
            //
            this._btnScreenStop.Enabled = false;
            this._btnScreenStop.Size = new System.Drawing.Size(80, 30);
            this._btnScreenStop.Text = "Dung";
            //
            // _lblResolution
            //
            this._lblResolution.AutoSize = true;
            this._lblResolution.ForeColor = System.Drawing.Color.DimGray;
            this._lblResolution.Margin = new System.Windows.Forms.Padding(15, 8, 0, 0);
            this._lblResolution.Text = "Do phan giai: -";
            //
            // _picRemote
            //
            this._picRemote.BackColor = System.Drawing.Color.Black;
            this._picRemote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._picRemote.Dock = System.Windows.Forms.DockStyle.Fill;
            this._picRemote.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this._picRemote.TabStop = false;
            //
            // pageCalc
            //
            this.pageCalc.Controls.Add(this.calcRoot);
            this.pageCalc.Text = "Tinh toan";
            //
            // calcRoot
            //
            this.calcRoot.ColumnCount = 1;
            this.calcRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.calcRoot.Controls.Add(this.calcTop, 0, 0);
            this.calcRoot.Controls.Add(this.gbCalcHistory, 0, 1);
            this.calcRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.calcRoot.RowCount = 2;
            this.calcRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.calcRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // calcTop
            //
            this.calcTop.ColumnCount = 2;
            this.calcTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.calcTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.calcTop.Controls.Add(this.gbBasic, 0, 0);
            this.calcTop.Controls.Add(this.gbCheck, 1, 0);
            this.calcTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.calcTop.RowCount = 1;
            this.calcTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // gbBasic
            //
            this.gbBasic.Controls.Add(this.lblA);
            this.gbBasic.Controls.Add(this._txtCalcA);
            this.gbBasic.Controls.Add(this.lblOp);
            this.gbBasic.Controls.Add(this._cboOp);
            this.gbBasic.Controls.Add(this.lblB);
            this.gbBasic.Controls.Add(this._txtCalcB);
            this.gbBasic.Controls.Add(this.btnCalc);
            this.gbBasic.Controls.Add(this._lblCalcResult);
            this.gbBasic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbBasic.Text = "Phep toan co ban (+, -, *, /)";
            //
            // lblA
            //
            this.lblA.AutoSize = true;
            this.lblA.Location = new System.Drawing.Point(12, 32);
            this.lblA.Text = "So a:";
            //
            // _txtCalcA
            //
            this._txtCalcA.Location = new System.Drawing.Point(58, 29);
            this._txtCalcA.Width = 80;
            //
            // lblOp
            //
            this.lblOp.AutoSize = true;
            this.lblOp.Location = new System.Drawing.Point(150, 32);
            this.lblOp.Text = "Phep toan:";
            //
            // _cboOp
            //
            this._cboOp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboOp.Items.AddRange(new object[] {
            "+",
            "-",
            "*",
            "/"});
            this._cboOp.Location = new System.Drawing.Point(228, 28);
            this._cboOp.SelectedIndex = 0;
            this._cboOp.Width = 64;
            //
            // lblB
            //
            this.lblB.AutoSize = true;
            this.lblB.Location = new System.Drawing.Point(304, 32);
            this.lblB.Text = "So b:";
            //
            // _txtCalcB
            //
            this._txtCalcB.Location = new System.Drawing.Point(350, 29);
            this._txtCalcB.Width = 80;
            //
            // btnCalc
            //
            this.btnCalc.Location = new System.Drawing.Point(12, 72);
            this.btnCalc.Size = new System.Drawing.Size(100, 30);
            this.btnCalc.Text = "Tinh";
            //
            // _lblCalcResult
            //
            this._lblCalcResult.AutoSize = true;
            this._lblCalcResult.ForeColor = System.Drawing.Color.RoyalBlue;
            this._lblCalcResult.Location = new System.Drawing.Point(122, 78);
            //
            // gbCheck
            //
            this.gbCheck.Controls.Add(this.lblN);
            this.gbCheck.Controls.Add(this._txtCheckN);
            this.gbCheck.Controls.Add(this.btnCheck);
            this.gbCheck.Controls.Add(this._lblCheckResult);
            this.gbCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbCheck.Text = "Kiem tra so chan / le / nguyen to";
            //
            // lblN
            //
            this.lblN.AutoSize = true;
            this.lblN.Location = new System.Drawing.Point(12, 32);
            this.lblN.Text = "So nguyen n:";
            //
            // _txtCheckN
            //
            this._txtCheckN.Location = new System.Drawing.Point(112, 29);
            this._txtCheckN.Width = 100;
            //
            // btnCheck
            //
            this.btnCheck.Location = new System.Drawing.Point(12, 72);
            this.btnCheck.Size = new System.Drawing.Size(100, 30);
            this.btnCheck.Text = "Kiem tra";
            //
            // _lblCheckResult
            //
            this._lblCheckResult.AutoSize = true;
            this._lblCheckResult.ForeColor = System.Drawing.Color.RoyalBlue;
            this._lblCheckResult.Location = new System.Drawing.Point(122, 78);
            //
            // gbCalcHistory
            //
            this.gbCalcHistory.Controls.Add(this._txtCalcHistory);
            this.gbCalcHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbCalcHistory.Text = "Ket qua / Lich su";
            //
            // _txtCalcHistory
            //
            this._txtCalcHistory.BackColor = System.Drawing.Color.White;
            this._txtCalcHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtCalcHistory.Font = new System.Drawing.Font("Consolas", 9F);
            this._txtCalcHistory.Multiline = true;
            this._txtCalcHistory.ReadOnly = true;
            this._txtCalcHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // pageChat
            //
            this.pageChat.Controls.Add(this.chatRoot);
            this.pageChat.Text = "Chat";
            //
            // chatRoot
            //
            this.chatRoot.ColumnCount = 2;
            this.chatRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.chatRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chatRoot.Controls.Add(this.gbOnline, 0, 0);
            this.chatRoot.Controls.Add(this.chatRight, 1, 0);
            this.chatRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatRoot.RowCount = 1;
            this.chatRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // gbOnline
            //
            this.gbOnline.Controls.Add(this._lstOnline);
            this.gbOnline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbOnline.Text = "Dang online";
            //
            // _lstOnline
            //
            this._lstOnline.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lstOnline.IntegralHeight = false;
            //
            // chatRight
            //
            this.chatRight.ColumnCount = 1;
            this.chatRight.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chatRight.Controls.Add(this._txtChatView, 0, 0);
            this.chatRight.Controls.Add(this.chatInputRow, 0, 1);
            this.chatRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatRight.RowCount = 2;
            this.chatRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chatRight.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            //
            // _txtChatView
            //
            this._txtChatView.BackColor = System.Drawing.Color.White;
            this._txtChatView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtChatView.Font = new System.Drawing.Font("Consolas", 9F);
            this._txtChatView.Multiline = true;
            this._txtChatView.ReadOnly = true;
            this._txtChatView.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // chatInputRow
            //
            this.chatInputRow.ColumnCount = 3;
            this.chatInputRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.chatInputRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.chatInputRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.chatInputRow.Controls.Add(this._txtChatInput, 0, 0);
            this.chatInputRow.Controls.Add(this._btnChatSend, 1, 0);
            this.chatInputRow.Controls.Add(this._btnSendFile, 2, 0);
            this.chatInputRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatInputRow.RowCount = 1;
            this.chatInputRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // _txtChatInput
            //
            this._txtChatInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtChatInput.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            //
            // _btnChatSend
            //
            this._btnChatSend.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnChatSend.Margin = new System.Windows.Forms.Padding(0, 6, 6, 6);
            this._btnChatSend.Text = "Gui";
            //
            // _btnSendFile
            //
            this._btnSendFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this._btnSendFile.Margin = new System.Windows.Forms.Padding(0, 6, 6, 6);
            this._btnSendFile.Text = "Gui file";
            //
            // logPanel
            //
            this.logPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logPanel.Controls.Add(this._txtLog);
            this.logPanel.Controls.Add(this.lblLog);
            //
            // lblLog
            //
            this.lblLog.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLog.Height = 20;
            this.lblLog.Padding = new System.Windows.Forms.Padding(6, 3, 0, 0);
            this.lblLog.Text = "Nhat ky server";
            //
            // _txtLog
            //
            this._txtLog.BackColor = System.Drawing.Color.White;
            this._txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this._txtLog.Multiline = true;
            this._txtLog.ReadOnly = true;
            this._txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // ServerForm
            //
            this.ClientSize = new System.Drawing.Size(980, 680);
            this.Controls.Add(this.root);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(820, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Remote Control - SERVER (May dieu khien)";
            this.logPanel.ResumeLayout(false);
            this.logPanel.PerformLayout();
            this.chatInputRow.ResumeLayout(false);
            this.chatInputRow.PerformLayout();
            this.chatRight.ResumeLayout(false);
            this.chatRight.PerformLayout();
            this.gbOnline.ResumeLayout(false);
            this.chatRoot.ResumeLayout(false);
            this.pageChat.ResumeLayout(false);
            this.gbCalcHistory.ResumeLayout(false);
            this.gbCalcHistory.PerformLayout();
            this.gbCheck.ResumeLayout(false);
            this.gbCheck.PerformLayout();
            this.gbBasic.ResumeLayout(false);
            this.gbBasic.PerformLayout();
            this.calcTop.ResumeLayout(false);
            this.calcRoot.ResumeLayout(false);
            this.pageCalc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picRemote)).EndInit();
            this.screenTop.ResumeLayout(false);
            this.screenTop.PerformLayout();
            this.screenLayout.ResumeLayout(false);
            this._pageScreen.ResumeLayout(false);
            this.keylogTop.ResumeLayout(false);
            this.keylogLayout.ResumeLayout(false);
            this.pageKeylog.ResumeLayout(false);
            this.flowControl.ResumeLayout(false);
            this.flowControl.PerformLayout();
            this.pageControl.ResumeLayout(false);
            this._tabs.ResumeLayout(false);
            this.gbClients.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.top.ResumeLayout(false);
            this.top.PerformLayout();
            this.root.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
