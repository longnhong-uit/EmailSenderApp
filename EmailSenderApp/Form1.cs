using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmailSenderApp
{
    public partial class Form1 : Form
    {
        private readonly List<string> _attachmentPaths = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddFile_Click(object sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Chọn tệp đính kèm",
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string filePath in openFileDialog.FileNames)
                {
                    if (!_attachmentPaths.Contains(filePath))
                    {
                        _attachmentPaths.Add(filePath);
                        lstFiles.Items.Add(Path.GetFileName(filePath));
                    }
                }
            }
        }

        private void btnRmvFile_Click(object sender, EventArgs e)
        {
            int selectedIndex = lstFiles.SelectedIndex;
            if (selectedIndex < 0)
            {
                MessageBox.Show("Hãy chọn một tệp trong danh sách để xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _attachmentPaths.RemoveAt(selectedIndex);
            lstFiles.Items.RemoveAt(selectedIndex);
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string fromEmail = txtSender.Text.Trim();
            string appPassword = txtPass.Text.Replace(" ", "").Trim();
            string toEmail = txtReceiver.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = txtDetail.Text;

            if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(appPassword) || string.IsNullOrEmpty(toEmail))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email người gửi, Password và Email người nhận.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSend.Enabled = false;
            btnAddFile.Enabled = false;
            btnRmvFile.Enabled = false;
            btnSend.Text = "Đang gửi...";

            try
            {
                await SendEmailAsync(fromEmail, appPassword, toEmail, subject, body, _attachmentPaths);
                MessageBox.Show("Gửi email thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gửi email thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnAddFile.Enabled = true;
                btnRmvFile.Enabled = true;
                btnSend.Text = "Gửi";
            }
        }

        private async Task SendEmailAsync(
            string fromEmail,
            string appPassword,
            string toEmail,
            string subject,
            string body,
            List<string> attachmentPaths)
        {
            using var message = new MailMessage();
            message.From = new MailAddress(fromEmail);
            message.To.Add(new MailAddress(toEmail));
            message.Subject = subject;
            message.Body = body;

            message.SubjectEncoding = Encoding.UTF8;
            message.BodyEncoding = Encoding.UTF8;
            message.HeadersEncoding = Encoding.UTF8;
            message.IsBodyHtml = false;

            foreach (string path in attachmentPaths)
            {
                if (File.Exists(path))
                {
                    message.Attachments.Add(new Attachment(path));
                }
            }

            using var smtpClient = new SmtpClient("smtp.gmail.com", 587);
            smtpClient.EnableSsl = true;
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Credentials = new NetworkCredential(fromEmail, appPassword);

            await smtpClient.SendMailAsync(message);
        }
    }
}