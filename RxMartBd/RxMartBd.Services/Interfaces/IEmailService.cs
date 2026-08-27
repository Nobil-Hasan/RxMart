using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace RxMartBd.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string toEmail, string userName);

        // NEW: Method signature for sending the password reset link
        Task SendPasswordResetEmailAsync(string toEmail, string resetLink);
    }
}