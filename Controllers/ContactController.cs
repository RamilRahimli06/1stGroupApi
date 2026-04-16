using AuthApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : ControllerBase
    {
        [HttpPost("send")]
        public IActionResult SendMail([FromBody] ContactFormDto model)
        {
            if (string.IsNullOrEmpty(model.Email))
                return BadRequest(new { error = "Email boş ola bilməz" });

            try
            {
                var smtp = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("ramiler-apa104@code.edu.az", "ipcp ddkt qgji unzn"),
                    EnableSsl = true,
                };

               
                var adminMail = new MailMessage
                {
                    From = new MailAddress("ramiler-apa104@code.edu.az"),
                    Subject = "Yeni müraciət",
                    Body = $@"
Ad: {model.FirstName} {model.LastName}
Email: {model.Email}
Telefon: {model.PhoneNumber}
Kurs: {model.Course}

Mesaj:
{model.Message}
"
                };

                
                adminMail.To.Add("ramiler-apa104@code.edu.az");

               
                adminMail.ReplyToList.Add(new MailAddress(model.Email));


                
                var userMail = new MailMessage
                {
                    From = new MailAddress("ramiler-apa104@code.edu.az"),
                    Subject = "Müraciətiniz qəbul edildi",
                    Body = $@"
Salam {model.FirstName},

Müraciətiniz uğurla qəbul edildi.

Hörmətlə,
1st Group Academy
"
                };

                userMail.To.Add(model.Email);

                
                smtp.Send(adminMail);
                smtp.Send(userMail);

                return Ok(new { message = "Hər iki email göndərildi" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}