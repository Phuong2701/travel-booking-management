using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.Configuration;

public static class MailHelper
{
    private static string passWord = ConfigurationManager.AppSettings["PasswordEmail"];
    private static string email = ConfigurationManager.AppSettings["Email"];
    public static bool SendMail(string name, string subject, string content,string toMail)
    {
        bool rs = false;
        try
        {
            MailMessage message = new MailMessage();
            var smtp = new System.Net.Mail.SmtpClient();
            {
                //cấu hình smtpClient
                smtp.Host = "smtp.gmail.com";//Địa chỉ máy chủ SMTP, ở đây sử dụng máy chủ Gmail
                smtp.Port = 587;//Cổng SMTP để kết nối, sử dụng 587 cho Gmail với SSL
                smtp.EnableSsl = true;//Kích hoạt SSL để bảo mật kết nối
                smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;//Xác định phương thức gửi email, sử dụng Network cho kết nối mạng.
                smtp.UseDefaultCredentials = false;//Đặt thành false để sử dụng thông tin đăng nhập tùy chỉnh.
                smtp.Credentials = new NetworkCredential(email, passWord);// Cung cấp thông tin đăng nhập(địa chỉ email và mật khẩu) cho SMTP.
            }
            //Thiết lập thông tin email
            MailAddress fromAddress = new MailAddress(email, name);
            message.From = fromAddress;
            message.To.Add(toMail);
            message.Subject = subject;
            message.IsBodyHtml = true;
            message.Body = content;
            //gửi mail
            smtp.Send(message);
            rs = true;
        }
        catch(Exception)
        {
            rs = false;
        }
        return rs;

        
    }
}

