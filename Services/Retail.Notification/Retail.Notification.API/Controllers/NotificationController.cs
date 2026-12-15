using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Retail.Notification.API.DTOs;
using Retail.Notification.API.Interfaces;

namespace Retail.Notification.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(
            IEmailService emailService,
            ILogger<NotificationController> logger)
        {
            _emailService = emailService;
            _logger = logger;
        }

        [HttpPost("send-email")]
        public async Task<IActionResult> SendEmail(
            [FromBody] SendEmailRequest request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid ||
                string.IsNullOrWhiteSpace(request.ToEmail) ||
                !System.Net.Mail.MailAddress.TryCreate(
                    request.ToEmail, out _) ||
                string.IsNullOrWhiteSpace(request.Subject) ||
                string.IsNullOrWhiteSpace(request.Body))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid email request."
                });
            }

            try
            {
                await _emailService.SendEmailAsync(
                    request.ToEmail,
                    request.Subject,
                    request.Body,
                    request.IsHtml,
                    cancellationToken);

                return Ok(new
                {
                    success = true,
                    message = "Email sent successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Email sending failed for {Email}",
                    request.ToEmail);

                return StatusCode(500, new
                {
                    success = false,
                    message = "Unable to send email."
                });
            }
        }
    }
}
