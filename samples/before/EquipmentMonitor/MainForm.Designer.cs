namespace EquipmentMonitor
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainMenu = new System.Windows.Forms.MainMenu(this.components);
            this.menuFile = new System.Windows.Forms.MenuItem();
            this.menuConnect = new System.Windows.Forms.MenuItem();
            this.menuDisconnect = new System.Windows.Forms.MenuItem();
            this.menuSep = new System.Windows.Forms.MenuItem();
            this.menuExit = new System.Windows.Forms.MenuItem();
            this.logContextMenu = new System.Windows.Forms.ContextMenu();
            this.menuClearLog = new System.Windows.Forms.MenuItem();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblBaud = new System.Windows.Forms.Label();
            this.txtBaud = new System.Windows.Forms.TextBox();
            this.txtCommand = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // mainMenu  (MainMenu/MenuItem/ContextMenu were removed in .NET Core 3.1)
            //
            this.mainMenu.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] { this.menuFile });
            this.menuFile.Index = 0;
            this.menuFile.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
                this.menuConnect, this.menuDisconnect, this.menuSep, this.menuExit });
            this.menuFile.Text = "&File";
            this.menuConnect.Index = 0;
            this.menuConnect.Text = "&Connect";
            this.menuConnect.Click += new System.EventHandler(this.menuConnect_Click);
            this.menuDisconnect.Index = 1;
            this.menuDisconnect.Text = "&Disconnect";
            this.menuDisconnect.Click += new System.EventHandler(this.menuDisconnect_Click);
            this.menuSep.Index = 2;
            this.menuSep.Text = "-";
            this.menuExit.Index = 3;
            this.menuExit.Text = "E&xit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            //
            // logContextMenu
            //
            this.logContextMenu.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] { this.menuClearLog });
            this.menuClearLog.Index = 0;
            this.menuClearLog.Text = "Clear log";
            this.menuClearLog.Click += new System.EventHandler(this.menuClearLog_Click);
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(12, 15);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(29, 13);
            this.lblPort.Text = "Port:";
            //
            // txtPort
            //
            this.txtPort.Location = new System.Drawing.Point(50, 12);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(70, 20);
            this.txtPort.TabIndex = 0;
            //
            // lblBaud
            //
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(130, 15);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(35, 13);
            this.lblBaud.Text = "Baud:";
            //
            // txtBaud
            //
            this.txtBaud.Location = new System.Drawing.Point(170, 12);
            this.txtBaud.Name = "txtBaud";
            this.txtBaud.Size = new System.Drawing.Size(60, 20);
            this.txtBaud.TabIndex = 1;
            //
            // txtCommand
            //
            this.txtCommand.Location = new System.Drawing.Point(12, 40);
            this.txtCommand.Name = "txtCommand";
            this.txtCommand.Size = new System.Drawing.Size(300, 20);
            this.txtCommand.TabIndex = 2;
            //
            // btnSend
            //
            this.btnSend.Location = new System.Drawing.Point(318, 38);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(75, 23);
            this.btnSend.TabIndex = 3;
            this.btnSend.Text = "Send";
            this.btnSend.UseVisualStyleBackColor = true;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // lstLog
            //
            this.lstLog.ContextMenu = this.logContextMenu;
            this.lstLog.FormattingEnabled = true;
            this.lstLog.Location = new System.Drawing.Point(12, 70);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(381, 199);
            this.lstLog.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 278);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(73, 13);
            this.lblStatus.Text = "Disconnected";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(405, 300);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.txtPort);
            this.Controls.Add(this.lblBaud);
            this.Controls.Add(this.txtBaud);
            this.Controls.Add(this.txtCommand);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.lblStatus);
            this.Menu = this.mainMenu;
            this.Name = "MainForm";
            this.Text = "Equipment Monitor";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MainMenu mainMenu;
        private System.Windows.Forms.MenuItem menuFile;
        private System.Windows.Forms.MenuItem menuConnect;
        private System.Windows.Forms.MenuItem menuDisconnect;
        private System.Windows.Forms.MenuItem menuSep;
        private System.Windows.Forms.MenuItem menuExit;
        private System.Windows.Forms.ContextMenu logContextMenu;
        private System.Windows.Forms.MenuItem menuClearLog;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.TextBox txtBaud;
        private System.Windows.Forms.TextBox txtCommand;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Label lblStatus;
    }
}
