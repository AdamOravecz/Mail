using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sendmail.Models.DTOs;
using Sendmail.Services.IMail;

namespace Sendmail.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SendMailController : ControllerBase
    {
        private readonly ISend send;
        public SendMailController(ISend send)
        {
            this.send = send;
        }
        [HttpPost]
        public ActionResult SendMail(SendMailDto sendMailDto)
        {
            try
            {
                send.Send(sendMailDto);
                return Ok("Email sent successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error sending email: {ex.Message}");
            }
        }
    }
}
