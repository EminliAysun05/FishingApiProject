using FishingApiUniProject.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace FishingApiUniProject.Controllers
{
    public class EmailController : Controller
    {
        private readonly EmailService _emailService;

        public EmailController(EmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public IActionResult SendEmail([FromBody] EmailRequest request)
        {
            if (string.IsNullOrEmpty(request.ToEmail))
                return BadRequest("Receiver email is required.");

            string subject = "🎣 Welcome to Fishing Club!";
            string body = $@"<html lang=""az"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Instagram - E-posta Listenizden çık</title>
    <style>
        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}

        body {{
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Helvetica, Arial, sans-serif;
            background-color: #f5f5f5;
            padding: 40px 20px;
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
        }}

        .container {{
            background-color: #ffffff;
            max-width: 500px;
            width: 100%;
            padding: 60px 40px;
            text-align: center;
            border-radius: 8px;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.12);
        }}

        .logo {{
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 12px;
            margin-bottom: 40px;
        }}

        .instagram-icon {{
            width: 32px;
            height: 32px;
            background: linear-gradient(45deg, #f09433 0%, #e6683c 25%, #dc2743 50%, #cc2366 75%, #bc1888 100%);
            border-radius: 6px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-weight: bold;
            font-size: 18px;
        }}

        .logo-text {{
            font-size: 28px;
            font-weight: 500;
            color: #000;
            font-style: italic;
        }}

        .greeting {{
            font-size: 16px;
            color: #757575;
            margin-bottom: 24px;
            text-align: left;
        }}

        .greeting strong {{
            color: #000;
            font-weight: 600;
        }}

        .message {{
            font-size: 15px;
            color: #757575;
            line-height: 1.6;
            margin-bottom: 32px;
            text-align: left;
        }}

        .button-container {{
            display: flex;
            flex-direction: column;
            gap: 12px;
            margin-bottom: 32px;
        }}

        .btn {{
            padding: 12px 20px;
            border: none;
            border-radius: 6px;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
            transition: background-color 0.2s;
        }}

        .btn-primary {{
            background-color: #0a66c2;
            color: white;
        }}

        .btn-primary:hover {{
            background-color: #085ab0;
        }}

        .btn-secondary {{
            background-color: #0a66c2;
            color: white;
        }}

        .btn-secondary:hover {{
            background-color: #085ab0;
        }}

        .info-text {{
            font-size: 14px;
            color: #757575;
            margin-bottom: 24px;
            text-align: left;
            line-height: 1.5;
        }}

        .info-text a {{
            color: #0a66c2;
            text-decoration: none;
        }}

        .info-text a:hover {{
            text-decoration: underline;
        }}

        .security-info {{
            font-size: 13px;
            color: #757575;
            text-align: left;
            line-height: 1.6;
            margin-bottom: 40px;
        }}

        .divider {{
            height: 1px;
            background-color: #e0e0e0;
            margin: 32px 0;
        }}

        .footer {{
            text-align: center;
        }}

        .footer-text {{
            font-size: 12px;
            color: #999;
            margin-bottom: 8px;
        }}

        .meta-logo {{
            font-weight: 600;
            color: #f02849;
            font-size: 12px;
        }}

        .copyright {{
            font-size: 11px;
            color: #ccc;
            margin-top: 16px;
        }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""logo"">
            <div class=""instagram-icon"">📷</div>
            <div class=""logo-text"">Instagram</div>
        </div>

        <div class=""greeting"">
            Hi <strong>th_aysnn</strong>,
        </div>

        <div class=""message"">
            Sorry to hear you're having trouble logging into Instagram. We got a message that you forgot your password. If this was you, you can get right back into your account or reset your password now.
        </div>

        <div class=""button-container"">
            <a href='https://localhost:5001/verify.html?email={request.ToEmail}'  class=""btn btn-primary"">Log in as th_aysnn</a>
            <button class=""btn btn-secondary"">Reset your password</button>
        </div>

        <div class=""info-text"">
            If you didn't request a login link or a password reset, you can ignore this message and <a href=""#"">learn more about why you may have received it</a>.
        </div>

        <div class=""security-info"">
            Only people who know your Instagram password or click the login link in this email can log into your account.
        </div>

        <div class=""divider""></div>

        <div class=""footer"">
            <div class=""footer-text"">from</div>
            <div class=""meta-logo"">ⓜ Meta</div>
            <div class=""copyright"">© Instagram, Meta Platforms, Inc., 1601 Willow Road, Menlo Park, CA 94025</div>
        </div>
    </div>
</body>
</html>";

            _emailService.Send(request.ToEmail, subject, body);
            return Ok(new { message = "Email sent successfully!" });
        }
    }
    // <a href='https://localhost:5001/verify.html?email={request.ToEmail}' class='btn'>
    public class EmailRequest
    {
        public string ToEmail { get; set; }
    }
}
