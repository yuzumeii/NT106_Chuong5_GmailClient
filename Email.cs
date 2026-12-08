using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_Chuong5_GmailClient
{
    public partial class Email : Form
    {
        private const string gmailSMTP_Host = "smtp.gmail.com";
        private const int gmailSMTP_Port = 587;
        private readonly List<string> _attachmentPaths = [];
        public Email()
        {
            InitializeComponent();
        }

        private static async Task<string> SendGmailAsync(
            MailboxAddress fromAddr,
            MailboxAddress toAddr,
            string appPassword,
            string subject,
            string body,
            List<string> attachments)
        {
            using MimeMessage message = new();
            message.From.Add(fromAddr);
            message.To.Add(toAddr);
            message.Subject = subject; 
            BodyBuilder builder = new()
            {
                TextBody = body
            };

            foreach (string path in attachments)
            {
                if (File.Exists(path))
                {
                    await builder.Attachments.AddAsync(path);
                }
            }

            message.Body = builder.ToMessageBody();
            using MemoryStream logStream = new();
            using (ProtocolLogger logger = new(logStream, leaveOpen: true))
            using (SmtpClient client = new(logger))
            {
                await client.ConnectAsync(gmailSMTP_Host, gmailSMTP_Port, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(fromAddr.Address, appPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            return Encoding.UTF8.GetString(logStream.ToArray());
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new()
            {
                Title = "Choose file want to attach",
                Multiselect = true
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                foreach (string filePath in dialog.FileNames)
                {
                    if (!_attachmentPaths.Contains(filePath))
                    {
                        _attachmentPaths.Add(filePath);
                        lstAttachment.Items.Add(Path.GetFileName(filePath));
                    }
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = lstAttachment.SelectedIndex;
            if (index >= 0)
            {
                _attachmentPaths.RemoveAt(index);
                lstAttachment.Items.RemoveAt(index);
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtAppPassword.Text.Replace(" ", "").Trim();
            string toEmail = txtTo.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = rtbBody.Text;

            if (!MailboxAddress.TryParse(fromEmail, out MailboxAddress? fromAddr))
            {
                MessageBox.Show("gmail address is incorrect", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFrom.Focus();
                return;
            }

            if (string.IsNullOrEmpty(appPassword))
            {
                MessageBox.Show("enter your 16 character of gmail app password", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAppPassword.Focus();
                return;
            }

            if (!MailboxAddress.TryParse(toEmail, out MailboxAddress? toAddr))
            {
                MessageBox.Show("receiver's email address is incorrect", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(subject))
            {
                MessageBox.Show("enter subject", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubject.Focus();
                return;
            }

            btnSend.Enabled = false;
            btnSend.Text = "Sending";
            rtbLog.Clear();
            try
            {
                string protocolLog = await SendGmailAsync(fromAddr!, toAddr!, appPassword, subject, body, _attachmentPaths);
                rtbLog.Text = protocolLog;
                MessageBox.Show("finish to send email ", "finish", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("authentication error. Double check your gmail address and app password", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"cannot send email:\n{ex.Message}", "error of SMTP",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnSend.Text = "Send";
            }
        }
    }
}
