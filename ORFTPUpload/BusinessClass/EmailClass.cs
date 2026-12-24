using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ORFTPUpload.BusinessClass
{
    public class EmailClass
    {
        public string mailservername { get; set; }
        public string fromEmail { get; set; }

        public List<string> mailToUser { get; set; }

        public string mailSubject { get; set; }

        public string mailBody { get; set; }



        public void SendMail()
        {


            SmtpClient smtp = new SmtpClient();
            smtp.Host = mailservername;

            MailMessage mail = new MailMessage();

            MailAddress from_email = new MailAddress(fromEmail);
            mail.From = from_email;


         

            if (mailToUser.Count>0)
            {
                foreach (var user in mailToUser)
                {
                    mail.To.Add(new MailAddress(user)); ;
                }
            }


            mail.Subject = mailSubject;

            mail.IsBodyHtml = true;

            mail.Body = mailBody;

            smtp.Send(mail);
            mail.Dispose();

        }


    }
}
