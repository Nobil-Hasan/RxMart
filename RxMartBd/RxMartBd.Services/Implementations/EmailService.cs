using Microsoft.Extensions.Configuration;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using RxMartBd.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace RxMartBd.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string userName)
        {
            // The null-forgiving operators (!) fix the CS8604 compiler warnings
            var host = _config["SmtpSettings:Host"]!;
            var port = int.Parse(_config["SmtpSettings:Port"]!);
            var username = _config["SmtpSettings:Username"]!;
            var password = _config["SmtpSettings:Password"]!;
            var senderEmail = _config["SmtpSettings:SenderEmail"]!;
            var senderName = _config["SmtpSettings:SenderName"]!;

            // A high-end, minimalist HTML template for a premium marketplace feel
            var body = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 30px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <div style='text-align: center; margin-bottom: 30px;'>
                    <h1 style='color: #0056b3; margin: 0; font-size: 28px; letter-spacing: 1px;'>RxMart</h1>
                    <p style='color: #888; font-size: 14px; margin-top: 5px; text-transform: uppercase; letter-spacing: 2px;'>The Ultimate Digital Marketplace</p>
                </div>
                
                <h2 style='color: #333;'>Welcome to the club, {userName}!</h2>
                
                <p style='color: #555; line-height: 1.6; font-size: 16px;'>
                    Your account has been successfully created. We are absolutely thrilled to have you onboard. Get ready to explore an exclusive collection of premium products and unbeatable flash deals.
                </p>
                
                <div style='text-align: center; margin: 40px 0;'>
                    <a href='https://localhost:4200/login' style='background-color: #0056b3; color: #ffffff; padding: 14px 28px; text-decoration: none; font-weight: bold; border-radius: 6px; font-size: 16px;'>Start Shopping Now</a>
                </div>
                
                <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;' />
                
                <p style='color: #999; font-size: 12px; text-align: center;'>
                    If you didn't create this account, you can safely ignore this email.<br>
                    &copy; {DateTime.Now.Year} RxMart. All rights reserved.
                </p>
            </div>";

            // 1. Build the MimeMessage using MimeKit
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(new MailboxAddress(userName, toEmail));
            message.Subject = "Welcome to RxMart - Your Account is Ready!";

            // 2. Attach your premium HTML template to the BodyBuilder
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = bodyBuilder.ToMessageBody();

            // 3. Send using MailKit's SmtpClient
            using var client = new SmtpClient();

            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(username, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        // NEW: Method for sending the password reset link
        public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
        {
            var host = _config["SmtpSettings:Host"]!;
            var port = int.Parse(_config["SmtpSettings:Port"]!);
            var username = _config["SmtpSettings:Username"]!;
            var password = _config["SmtpSettings:Password"]!;
            var senderEmail = _config["SmtpSettings:SenderEmail"]!;
            var senderName = _config["SmtpSettings:SenderName"]!;

            var body = $@"
            <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 30px; border: 1px solid #e0e0e0; border-radius: 8px;'>
                <div style='text-align: center; margin-bottom: 30px;'>
                    <h1 style='color: #0056b3; margin: 0; font-size: 28px; letter-spacing: 1px;'>RxMart</h1>
                    <p style='color: #888; font-size: 14px; margin-top: 5px; text-transform: uppercase; letter-spacing: 2px;'>The Ultimate Digital Marketplace</p>
                </div>
                
                <h2 style='color: #333;'>Password Reset Request</h2>
                
                <p style='color: #555; line-height: 1.6; font-size: 16px;'>
                    We received a request to reset the password associated with this email address. Click the button below to securely choose a new password.
                </p>
                
                <div style='text-align: center; margin: 40px 0;'>
                    <a href='{resetLink}' style='background-color: #0056b3; color: #ffffff; padding: 14px 28px; text-decoration: none; font-weight: bold; border-radius: 6px; font-size: 16px;'>Reset Password</a>
                </div>
                
                <hr style='border: none; border-top: 1px solid #eee; margin: 30px 0;' />
                
                <p style='color: #999; font-size: 12px; text-align: center;'>
                    If you did not request this, you can safely ignore this email. This secure link will expire in 15 minutes.<br>
                    &copy; {DateTime.Now.Year} RxMart. All rights reserved.
                </p>
            </div>";

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "RxMart - Password Reset Request";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(username, password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}