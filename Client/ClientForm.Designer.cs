namespace RemoteControl.Client
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.Panel top;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox _txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox _txtPort;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox _txtName;
        private System.Windows.Forms.Button _btnConnect;
        private System.Windows.Forms.Button _btnDisconnect;
        private System.Windows.Forms.Label _lblStatus;

        private System.Windows.Forms.TabControl _tabs;

        private System.Windows.Forms.TabPage pageKeylog;
        private System.Windows.Forms.Label lblKeylogNote;
        private System.Windows.Forms.TextBox _txtKeylog;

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
            this.lblHost = new System.Windows.Forms.Label();
            this._txtHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this._txtPort = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this._txtName = new System.Windows.Forms.TextBox();
            this._btnConnect = new System.Windows.Forms.Button();
            this._btnDisconnect = new System.Windows.Forms.Button();
            this._lblStatus = new System.Windows.Forms.Label();
            this._tabs = new System.Windows.Forms.TabControl();
            this.pageKeylog = new System.Windows.Forms.TabPage();
            this.lblKeylogNote = new System.Windows.Forms.Label();
            this._txtKeylog = new System.Windows.Forms.TextBox();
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
            this._tabs.SuspendLayout();
            this.pageKeylog.SuspendLayout();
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
            this.root.Controls.Add(this._tabs, 0, 1);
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
            this.top.Controls.Add(this.lblHost);
            this.top.Controls.Add(this._txtHost);
            this.top.Controls.Add(this.lblPort);
            this.top.Controls.Add(this._txtPort);
            this.top.Controls.Add(this.lblName);
            this.top.Controls.Add(this._txtName);
            this.top.Controls.Add(this._btnConnect);
            this.top.Controls.Add(this._btnDisconnect);
            this.top.Controls.Add(this._lblStatus);
            //
            // lblHost
            //
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(8, 16);
            this.lblHost.Text = "May chu:";
            //
            // _txtHost
            //
            this._txtHost.Location = new System.Drawing.Point(62, 12);
            this._txtHost.Text = "127.0.0.1";
            this._txtHost.Width = 120;
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(190, 16);
            this.lblPort.Text = "Cong:";
            //
            // _txtPort
            //
            this._txtPort.Location = new System.Drawing.Point(228, 12);
            this._txtPort.Text = "8888";
            this._txtPort.Width = 55;
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(292, 16);
            this.lblName.Text = "Ten:";
            //
            // _txtName
            //
            this._txtName.Location = new System.Drawing.Point(326, 12);
            this._txtName.Text = "Client";
            this._txtName.Width = 110;
            //
            // _btnConnect
            //
            this._btnConnect.Location = new System.Drawing.Point(448, 10);
            this._btnConnect.Size = new System.Drawing.Size(100, 30);
            this._btnConnect.Text = "Ket noi server";
            //
            // _btnDisconnect
            //
            this._btnDisconnect.Enabled = false;
            this._btnDisconnect.Location = new System.Drawing.Point(554, 10);
            this._btnDisconnect.Size = new System.Drawing.Size(80, 30);
            this._btnDisconnect.Text = "Ngat";
            //
            // _lblStatus
            //
            this._lblStatus.AutoSize = true;
            this._lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this._lblStatus.Location = new System.Drawing.Point(644, 16);
            this._lblStatus.Text = "Chua ket noi";
            //
            // _tabs
            //
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.Controls.Add(this.pageKeylog);
            this._tabs.Controls.Add(this.pageChat);
            //
            // pageKeylog
            //
            this.pageKeylog.Controls.Add(this._txtKeylog);
            this.pageKeylog.Controls.Add(this.lblKeylogNote);
            this.pageKeylog.Text = "Keylog";
            //
            // lblKeylogNote
            //
            this.lblKeylogNote.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKeylogNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblKeylogNote.Height = 24;
            this.lblKeylogNote.Padding = new System.Windows.Forms.Padding(6, 4, 0, 0);
            this.lblKeylogNote.Text = "Keylog do may dieu khien bat/tat. Cua so nay chi hien thi du lieu ghi duoc.";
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
            this.lblLog.Text = "Nhat ky";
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
            // ClientForm
            //
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.root);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(760, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Remote Control - CLIENT (May bi dieu khien)";
            this.logPanel.ResumeLayout(false);
            this.logPanel.PerformLayout();
            this.chatInputRow.ResumeLayout(false);
            this.chatInputRow.PerformLayout();
            this.chatRight.ResumeLayout(false);
            this.chatRight.PerformLayout();
            this.gbOnline.ResumeLayout(false);
            this.chatRoot.ResumeLayout(false);
            this.pageChat.ResumeLayout(false);
            this.pageKeylog.ResumeLayout(false);
            this.pageKeylog.PerformLayout();
            this._tabs.ResumeLayout(false);
            this.top.ResumeLayout(false);
            this.top.PerformLayout();
            this.root.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
