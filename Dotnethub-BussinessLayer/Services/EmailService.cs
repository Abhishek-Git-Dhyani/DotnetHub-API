using Dotnethub_BussinessLayer.OptionSnapshots;
using Dotnethub_DataAccessLayer.Entities.ValueObjects;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Dotnethub_BussinessLayer.Services
{
    public class EmailService<T> : INotification<T> where T : MailAddress
    {
        private readonly MailSetting mail_Setting;
        public EmailService(IOptionsSnapshot<MailSetting> option)
        {
            this.mail_Setting = option.Value;
        }
        public async Task Notify(T addresses)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(mail_Setting.Name, mail_Setting.EmailId));
            message.To.Add(new MailboxAddress(addresses.EmailToName, addresses.EmailToId));
            message.Subject = addresses.EmailSubject;

            message.Body = new BodyBuilder
            {
                HtmlBody = addresses.EmailBody
            }.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                mail_Setting.Host,
                mail_Setting.Port,
                mail_Setting.UseSSL);

            await client.AuthenticateAsync(
                mail_Setting.EmailId,
                mail_Setting.Password);

            var request = new SendRequest(message);

            await client.SendAsync(request);

            await client.DisconnectAsync(true);
        }
    }
}
