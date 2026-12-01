namespace EmailSenderApp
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
        private void InitializeComponent()
        {
            txtSender = new TextBox();
            txtPass = new TextBox();
            txtReceiver = new TextBox();
            lblSender = new Label();
            lblReceiver = new Label();
            lblPass = new Label();
            txtSubject = new TextBox();
            lblSubject = new Label();
            txtDetail = new TextBox();
            btnSend = new Button();
            btnAddFile = new Button();
            btnRmvFile = new Button();
            lstFiles = new ListBox();
            SuspendLayout();
            // 
            // txtSender
            // 
            txtSender.Location = new Point(172, 8);
            txtSender.Name = "txtSender";
            txtSender.PlaceholderText = "Nhập Email người gửi";
            txtSender.Size = new Size(336, 27);
            txtSender.TabIndex = 0;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(172, 56);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '*';
            txtPass.PlaceholderText = "Nhập pass 16 kí tự";
            txtPass.Size = new Size(336, 27);
            txtPass.TabIndex = 1;
            // 
            // txtReceiver
            // 
            txtReceiver.Location = new Point(172, 109);
            txtReceiver.Name = "txtReceiver";
            txtReceiver.PlaceholderText = "Nhâp Email người nhận";
            txtReceiver.Size = new Size(336, 27);
            txtReceiver.TabIndex = 2;
            // 
            // lblSender
            // 
            lblSender.AutoSize = true;
            lblSender.Location = new Point(33, 16);
            lblSender.Name = "lblSender";
            lblSender.Size = new Size(115, 20);
            lblSender.TabIndex = 3;
            lblSender.Text = "Email người gửi";
            // 
            // lblReceiver
            // 
            lblReceiver.AutoSize = true;
            lblReceiver.Location = new Point(33, 112);
            lblReceiver.Name = "lblReceiver";
            lblReceiver.Size = new Size(125, 20);
            lblReceiver.TabIndex = 4;
            lblReceiver.Text = "Email người nhận";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Location = new Point(33, 64);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(70, 20);
            lblPass.TabIndex = 5;
            lblPass.Text = "Password";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(172, 158);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(336, 27);
            txtSubject.TabIndex = 6;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(33, 161);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(58, 20);
            lblSubject.TabIndex = 7;
            lblSubject.Text = "Tiêu đề";
            // 
            // txtDetail
            // 
            txtDetail.Location = new Point(33, 211);
            txtDetail.Multiline = true;
            txtDetail.Name = "txtDetail";
            txtDetail.PlaceholderText = "Nhập nội dung";
            txtDetail.Size = new Size(515, 210);
            txtDetail.TabIndex = 8;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(661, 15);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(100, 41);
            btnSend.TabIndex = 9;
            btnSend.Text = "Gửi";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnAddFile
            // 
            btnAddFile.Location = new Point(661, 78);
            btnAddFile.Name = "btnAddFile";
            btnAddFile.Size = new Size(100, 41);
            btnAddFile.TabIndex = 10;
            btnAddFile.Text = "Thêm tệp";
            btnAddFile.UseVisualStyleBackColor = true;
            btnAddFile.Click += btnAddFile_Click;
            // 
            // btnRmvFile
            // 
            btnRmvFile.Location = new Point(661, 142);
            btnRmvFile.Name = "btnRmvFile";
            btnRmvFile.Size = new Size(100, 41);
            btnRmvFile.TabIndex = 11;
            btnRmvFile.Text = "Xóa tệp";
            btnRmvFile.UseVisualStyleBackColor = true;
            btnRmvFile.Click += btnRmvFile_Click;
            // 
            // lstFiles
            // 
            lstFiles.FormattingEnabled = true;
            lstFiles.Location = new Point(576, 217);
            lstFiles.Name = "lstFiles";
            lstFiles.Size = new Size(199, 204);
            lstFiles.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstFiles);
            Controls.Add(btnRmvFile);
            Controls.Add(btnAddFile);
            Controls.Add(btnSend);
            Controls.Add(txtDetail);
            Controls.Add(lblSubject);
            Controls.Add(txtSubject);
            Controls.Add(lblPass);
            Controls.Add(lblReceiver);
            Controls.Add(lblSender);
            Controls.Add(txtReceiver);
            Controls.Add(txtPass);
            Controls.Add(txtSender);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSender;
        private TextBox txtPass;
        private TextBox txtReceiver;
        private Label lblSender;
        private Label lblReceiver;
        private Label lblPass;
        private TextBox txtSubject;
        private Label lblSubject;
        private TextBox txtDetail;
        private Button btnSend;
        private Button btnAddFile;
        private Button btnRmvFile;
        private ListBox lstFiles;
    }
}
