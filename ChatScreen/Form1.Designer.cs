namespace ChatScreen
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnHost;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.ListBox lstMessages;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.PictureBox picRemote;
        private System.Windows.Forms.Button btnStartShare;
        private System.Windows.Forms.Button btnStopShare;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblPort;

        private void InitializeComponent()
        {
            txtIP = new TextBox();
            txtPort = new TextBox();
            btnHost = new Button();
            btnConnect = new Button();
            lstMessages = new ListBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            picRemote = new PictureBox();
            btnStartShare = new Button();
            btnStopShare = new Button();
            lblIP = new Label();
            lblPort = new Label();
            ((System.ComponentModel.ISupportInitialize)picRemote).BeginInit();
            SuspendLayout();
            // 
            // txtIP
            // 
            txtIP.BackColor = Color.DarkSlateGray;
            txtIP.BorderStyle = BorderStyle.None;
            txtIP.Font = new Font("Segoe UI", 12F);
            txtIP.ForeColor = SystemColors.ControlLightLight;
            txtIP.Location = new Point(57, 41);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(197, 32);
            txtIP.TabIndex = 1;
            // 
            // txtPort
            // 
            txtPort.BackColor = Color.DarkSlateGray;
            txtPort.BorderStyle = BorderStyle.None;
            txtPort.Font = new Font("Segoe UI", 12F);
            txtPort.ForeColor = SystemColors.Window;
            txtPort.Location = new Point(57, 92);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(197, 32);
            txtPort.TabIndex = 3;
            // 
            // btnHost
            // 
            btnHost.Location = new Point(284, 31);
            btnHost.Name = "btnHost";
            btnHost.Size = new Size(103, 40);
            btnHost.TabIndex = 4;
            btnHost.Text = "Host";
            btnHost.UseVisualStyleBackColor = true;
            btnHost.Click += btnHost_Click;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(284, 82);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(103, 42);
            btnConnect.TabIndex = 5;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // lstMessages
            // 
            lstMessages.BackColor = Color.DarkSlateGray;
            lstMessages.BorderStyle = BorderStyle.None;
            lstMessages.ForeColor = SystemColors.InactiveBorder;
            lstMessages.FormattingEnabled = true;
            lstMessages.Location = new Point(12, 144);
            lstMessages.Name = "lstMessages";
            lstMessages.Size = new Size(438, 675);
            lstMessages.TabIndex = 6;
            lstMessages.UseWaitCursor = true;
            // 
            // txtMessage
            // 
            txtMessage.BackColor = Color.Gray;
            txtMessage.BorderStyle = BorderStyle.None;
            txtMessage.Font = new Font("Segoe UI", 12F);
            txtMessage.ForeColor = SystemColors.Window;
            txtMessage.Location = new Point(12, 787);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(350, 32);
            txtMessage.TabIndex = 7;
            txtMessage.TextChanged += txtMessage_TextChanged;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.Gray;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Popup;
            btnSend.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSend.ForeColor = Color.MintCream;
            btnSend.Location = new Point(359, 787);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(91, 32);
            btnSend.TabIndex = 8;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // picRemote
            // 
            picRemote.BorderStyle = BorderStyle.FixedSingle;
            picRemote.Location = new Point(471, 10);
            picRemote.Name = "picRemote";
            picRemote.Size = new Size(1152, 792);
            picRemote.SizeMode = PictureBoxSizeMode.Zoom;
            picRemote.TabIndex = 9;
            picRemote.TabStop = false;
            // 
            // btnStartShare
            // 
            btnStartShare.Location = new Point(471, 851);
            btnStartShare.Name = "btnStartShare";
            btnStartShare.Size = new Size(110, 42);
            btnStartShare.TabIndex = 10;
            btnStartShare.Text = "Start Share";
            btnStartShare.UseVisualStyleBackColor = true;
            btnStartShare.Click += btnStartShare_Click;
            // 
            // btnStopShare
            // 
            btnStopShare.Enabled = false;
            btnStopShare.Location = new Point(606, 851);
            btnStopShare.Name = "btnStopShare";
            btnStopShare.Size = new Size(124, 42);
            btnStopShare.TabIndex = 11;
            btnStopShare.Text = "Stop Share";
            btnStopShare.UseVisualStyleBackColor = true;
            btnStopShare.Click += btnStopShare_Click;
            // 
            // lblIP
            // 
            lblIP.AutoSize = true;
            lblIP.ForeColor = SystemColors.ButtonHighlight;
            lblIP.Location = new Point(12, 39);
            lblIP.Name = "lblIP";
            lblIP.Size = new Size(27, 25);
            lblIP.TabIndex = 0;
            lblIP.Text = "IP";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.ForeColor = SystemColors.ButtonHighlight;
            lblPort.Location = new Point(7, 91);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(44, 25);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 64);
            ClientSize = new Size(1647, 1019);
            Controls.Add(btnStopShare);
            Controls.Add(btnStartShare);
            Controls.Add(picRemote);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(lstMessages);
            Controls.Add(btnConnect);
            Controls.Add(btnHost);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtIP);
            Controls.Add(lblIP);
            ForeColor = Color.Purple;
            Name = "Form1";
            Text = "Chat & Screen Share";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picRemote).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
