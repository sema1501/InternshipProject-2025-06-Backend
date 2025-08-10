using System.Net;
using System.Net.Mail;
using InternshipBackend.Models;
using Microsoft.Extensions.Options;
using InternshipBackend.Services;

namespace InternshipBackend.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public SmtpEmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task SendPriceAlertAsync(User user, PriceAlert alert)
        {
            var message = new MailMessage
            {
                From = new MailAddress(_emailSettings.From),
                Subject = $"Fiyat Alarmı: {alert.CoinId.ToUpper()}",
                Body = $"Merhaba {user.Name},\n\n" +
                       $"{alert.CoinId.ToUpper()} için belirlediğiniz fiyat alarmı tetiklendi!\n\n" +
                       $"⏱ Tarih: {DateTime.UtcNow:dd.MM.yyyy HH:mm}\n" +
                       $"🎯 Hedef: {alert.AlertType} {alert.TargetPrice}\n" +
                       $"📝 Not: {alert.Notes ?? "Yok"}\n\n" +
                       $"İyi günler dileriz.\nInternshipCryptoBot",
                IsBodyHtml = false
            };

            message.To.Add(user.Email);

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(_emailSettings.From, _emailSettings.AppPassword),
                EnableSsl = true
            };

            await smtp.SendMailAsync(message);
        }
    }
}
