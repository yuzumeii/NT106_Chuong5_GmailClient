namespace NT106_Chuong5_GmailClient
{
    partial class Email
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
        private void InitializeComponent()
        {
            txtFrom = new TextBox();
            txtTo = new TextBox();
            txtAppPassword = new TextBox();
            txtSubject = new TextBox();
            rtbBody = new RichTextBox();
            rtbLog = new RichTextBox();
            lstAttachment = new ListBox();
            btnChoose = new Button();
            btnRemove = new Button();
            btnSend = new Button();
            lblSender = new Label();
            lblReceiver = new Label();
            lblAP = new Label();
            lblSubject = new Label();
            lblContent = new Label();
            lblAttach = new Label();
            lblProtocol = new Label();
            SuspendLayout();
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(83, 20);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(240, 27);
            txtFrom.TabIndex = 0;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(83, 59);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(240, 27);
            txtTo.TabIndex = 1;
            // 
            // txtAppPassword
            // 
            txtAppPassword.Location = new Point(464, 23);
            txtAppPassword.Name = "txtAppPassword";
            txtAppPassword.Size = new Size(286, 27);
            txtAppPassword.TabIndex = 2;
            txtAppPassword.UseSystemPasswordChar = true;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(464, 63);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(286, 27);
            txtSubject.TabIndex = 3;
            // 
            // rtbBody
            // 
            rtbBody.Location = new Point(12, 124);
            rtbBody.Name = "rtbBody";
            rtbBody.Size = new Size(738, 120);
            rtbBody.TabIndex = 4;
            rtbBody.Text = "";
            // 
            // rtbLog
            // 
            rtbLog.Location = new Point(12, 397);
            rtbLog.Name = "rtbLog";
            rtbLog.Size = new Size(738, 164);
            rtbLog.TabIndex = 5;
            rtbLog.Text = "";
            // 
            // lstAttachment
            // 
            lstAttachment.FormattingEnabled = true;
            lstAttachment.Location = new Point(12, 288);
            lstAttachment.Name = "lstAttachment";
            lstAttachment.Size = new Size(311, 64);
            lstAttachment.TabIndex = 6;
            // 
            // btnChoose
            // 
            btnChoose.Location = new Point(356, 288);
            btnChoose.Name = "btnChoose";
            btnChoose.Size = new Size(94, 29);
            btnChoose.TabIndex = 7;
            btnChoose.Text = "Choose";
            btnChoose.UseVisualStyleBackColor = true;
            btnChoose.Click += btnChoose_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(356, 323);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 29);
            btnRemove.TabIndex = 8;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(656, 305);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 29);
            btnSend.TabIndex = 9;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // lblSender
            // 
            lblSender.AutoSize = true;
            lblSender.Location = new Point(12, 23);
            lblSender.Name = "lblSender";
            lblSender.Size = new Size(55, 20);
            lblSender.TabIndex = 10;
            lblSender.Text = "Sender";
            // 
            // lblReceiver
            // 
            lblReceiver.AutoSize = true;
            lblReceiver.Location = new Point(12, 62);
            lblReceiver.Name = "lblReceiver";
            lblReceiver.Size = new Size(65, 20);
            lblReceiver.TabIndex = 11;
            lblReceiver.Text = "Receiver";
            // 
            // lblAP
            // 
            lblAP.AutoSize = true;
            lblAP.Location = new Point(356, 20);
            lblAP.Name = "lblAP";
            lblAP.Size = new Size(102, 20);
            lblAP.TabIndex = 12;
            lblAP.Text = "App Password";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(356, 66);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(58, 20);
            lblSubject.TabIndex = 13;
            lblSubject.Text = "Subject";
            // 
            // lblContent
            // 
            lblContent.AutoSize = true;
            lblContent.Location = new Point(12, 101);
            lblContent.Name = "lblContent";
            lblContent.Size = new Size(61, 20);
            lblContent.TabIndex = 14;
            lblContent.Text = "Content";
            // 
            // lblAttach
            // 
            lblAttach.AutoSize = true;
            lblAttach.Location = new Point(12, 258);
            lblAttach.Name = "lblAttach";
            lblAttach.Size = new Size(79, 20);
            lblAttach.TabIndex = 15;
            lblAttach.Text = "Attach File";
            // 
            // lblProtocol
            // 
            lblProtocol.AutoSize = true;
            lblProtocol.Location = new Point(12, 365);
            lblProtocol.Name = "lblProtocol";
            lblProtocol.Size = new Size(135, 20);
            lblProtocol.TabIndex = 16;
            lblProtocol.Text = "Log SMTP Protocol";
            // 
            // Email
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(762, 573);
            Controls.Add(lblProtocol);
            Controls.Add(lblAttach);
            Controls.Add(lblContent);
            Controls.Add(lblSubject);
            Controls.Add(lblAP);
            Controls.Add(lblReceiver);
            Controls.Add(lblSender);
            Controls.Add(btnSend);
            Controls.Add(btnRemove);
            Controls.Add(btnChoose);
            Controls.Add(lstAttachment);
            Controls.Add(rtbLog);
            Controls.Add(rtbBody);
            Controls.Add(txtSubject);
            Controls.Add(txtAppPassword);
            Controls.Add(txtTo);
            Controls.Add(txtFrom);
            Name = "Email";
            Text = "Email";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFrom;
        private TextBox txtTo;
        private TextBox txtAppPassword;
        private TextBox txtSubject;
        private RichTextBox rtbBody;
        private RichTextBox rtbLog;
        private ListBox lstAttachment;
        private Button btnChoose;
        private Button btnRemove;
        private Button btnSend;
        private Label lblSender;
        private Label lblReceiver;
        private Label lblAP;
        private Label lblSubject;
        private Label lblContent;
        private Label lblAttach;
        private Label lblProtocol;
    }
}
