using System.Net;
using System.Net.Mail;

namespace WavePoApiSln.HelperClasses
{
    public class EmailService
    {

    //     <add key = "mailId" value="wems@thewavegroup.com" />
    //<add key = "mailPass" value="Rtv567#" />
    //<add key = "MailSMTP" value="Mail.wavegroup.in" />
    //<add key = "PORT" value="4443" />



        public static void sendMaill(string emailId, string body, string subject)
        {
            //string mailId = ConfigurationManager.AppSettings["mailId"];
            //string mailPass = ConfigurationManager.AppSettings["mailPass"];
            //string MailSMTP = ConfigurationManager.AppSettings["MailSMTP"];

            string mailId = "wems@thewavegroup.com";
            string mailPass = "Rtv567#";
            string MailSMTP = "Mail.wavegroup.in";

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            MailMessage mail = new MailMessage();
            mail.To.Add(emailId);
            mail.From = new MailAddress(mailId);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = true;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = MailSMTP;
            smtp.Credentials = new System.Net.NetworkCredential
                 (mailId, mailPass);
            smtp.EnableSsl = true;
            smtp.Send(mail);
        }
    }
}
