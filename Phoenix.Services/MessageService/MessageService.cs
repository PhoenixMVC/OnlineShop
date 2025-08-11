using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Phoenix.OnlineShop.Services
{
    public class MessageService : IMessageService
    {

        public async Task SendEmailAsync(string email, string subject, string message)
        {
          
            using (var Client = new SmtpClient())
            {
                var Credential = new NetworkCredential
                {
                    UserName = "support@valmart.com",
                    Password = "0m5*2H8wx"
                };
                Client.Credentials = Credential;
                Client.Host = "mail.valmart.com";
                Client.Port = 25;
                Client.EnableSsl = false;
                using (var emailMessage = new MailMessage())
                {
                    emailMessage.To.Add(new MailAddress(email));
                    emailMessage.From = new MailAddress("support@valmart.com");
                    emailMessage.Subject = subject;
                    emailMessage.IsBodyHtml = true;
                    emailMessage.Body = message;

                    Client.Send(emailMessage);
                };
                await Task.CompletedTask;
            }
          //  return Task.FromResult(0);
        }

        public async Task<HttpResponseMessage> SendLookupAsync(string template, string number, string token)
        {
            string apiKey = "516B4D575362367167307443316E4A677426B765A47525964304F545172433849796867495A734E5879493D";

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://api.kavenegar.com");
                var data = new Dictionary<string, string>
                {
                    { "type", "sms" },
                    { "receptor", number },
                    { "token", token},
                    { "template", template }
                };
                return await client.PostAsync($"/v1/{apiKey}/verify/lookup.json", new FormUrlEncodedContent(data));
            }
        }

        public async Task<Kavenegar.Core.Models.SendResult> SendMultiMessageAsync(string numbers, string messages)
        {
            string apiKey = "516B4D575362367167307443316E4A574567B765A47525964304F545172433849796867495A734E5879493D";
            string sender = "10000100007770";
            Kavenegar.KavenegarApi api = new Kavenegar.KavenegarApi(apiKey);
            var result = await api.Send(sender, numbers, messages);

            return result;

        }
    }
}
