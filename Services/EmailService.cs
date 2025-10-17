using MailKit.Security;
using MimeKit.Text;
using MimeKit;
using MailKit.Net.Smtp;


namespace FishingApiUniProject.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Send(string toEmail, string subject, string body)
    {
        // create email message
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse("aysunae@code.edu.az"));
        email.To.Add(MailboxAddress.Parse(toEmail));
        email.Subject = subject;

        email.Body = new TextPart(TextFormat.Html) { Text = body };

        // send email
        using var smtp = new SmtpClient();
        smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        smtp.Authenticate("aysunae@code.edu.az", "hmce esff hfgy pggm");
        smtp.Send(email);
        smtp.Disconnect(true);
    }

    public void Send(List<string> toEmails, string subject, string body)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse("aysunae@code.edu.az"));

        foreach (var to in toEmails)
        {
            email.To.Add(MailboxAddress.Parse(to));
        }

        email.Subject = subject;
        email.Body = new TextPart(TextFormat.Html) { Text = body };

        using var smtp = new SmtpClient();
        smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        smtp.Authenticate("aysunae@code.edu.az", "hmce esff hfgy pggm");
        smtp.Send(email);
        smtp.Disconnect(true);
    }
}
