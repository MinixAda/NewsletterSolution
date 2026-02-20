using Core.Interfaces;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System.Threading.Tasks;
using System;

namespace NewsletterAPI.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                // Configuration SMTP
                var smtpSettings = _configuration.GetSection("SmtpSettings");
                var server = smtpSettings["Server"];
                var port = int.Parse(smtpSettings["Port"]);
                var senderName = smtpSettings["SenderName"];
                var senderEmail = smtpSettings["SenderEmail"];

                // Création du message
                var email = new MimeMessage();
                email.From.Add(new MailboxAddress(senderName, senderEmail));
                email.To.Add(MailboxAddress.Parse(to));
                email.Subject = subject;
                email.Body = new TextPart("html") { Text = body };

                // Envoi l'email
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(server, port, MailKit.Security.SecureSocketOptions.None);

                // Authentification (Option)
                var username = smtpSettings["Username"];
                var password = smtpSettings["Password"];
                if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                {
                    await smtp.AuthenticateAsync(username, password);
                }

                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                Console.WriteLine($"E-mail envoyé à {to} avec succès.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'envoi de l'e-mail : {ex.Message}");
                throw; // Relance l'exception pour la gestion des erreurs dans le contrôleur
            }
        }
    }
}