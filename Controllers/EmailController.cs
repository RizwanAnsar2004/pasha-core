using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Pasha_Core.Services;

namespace Pasha_Core.Controllers
{
    public class SendBulkEmailRequest
    {
        public required List<Guid> UserIds { get; set; }
        public required string Subject { get; set; }
        public required string HtmlBody { get; set; }
    }

    public class RenderedRecipientDto
    {
        public Guid RecipientId { get; set; }
        public required string Email { get; set; }
        public required string Subject { get; set; }
        public required string Html { get; set; }
    }

    public class SendRenderedRequest
    {
        public required List<RenderedRecipientDto> Recipients { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IConfiguration _config;

        public EmailController(IConfiguration config)
        {
            _config = config;
        }

        // GET /api/email/ping — liveness probe used by the Next.js mailer to
        // decide whether to attempt (and record) a send. No auth needed.
        [HttpGet("ping")]
        public IActionResult Ping() => Ok(new { ok = true });

        // POST /api/email/send  (internal, called by the Next.js app)
        // Sends emails already rendered by Next.js and updates email_recipients.
        // Guarded by the shared X-Internal-Secret header.
        [HttpPost("send")]
        public IActionResult Send(
            [FromBody] SendRenderedRequest request,
            [FromHeader(Name = "X-Internal-Secret")] string? secret)
        {
            var expected = _config.GetValue<string?>("InternalMailerSecret");
            if (string.IsNullOrEmpty(expected) || secret != expected)
                return Unauthorized();

            if (request.Recipients is null || request.Recipients.Count == 0)
                return BadRequest("At least one recipient is required.");

            var items = request.Recipients
                .Select(r => new RenderedRecipient
                {
                    RecipientId = r.RecipientId,
                    Email = r.Email,
                    Subject = r.Subject,
                    Html = r.Html,
                })
                .ToList();

            var jobId = BackgroundJob.Enqueue<EmailJob>(job => job.SendRenderedAsync(items));
            return Accepted(new { jobId, queued = items.Count });
        }

        // POST /api/email/send-bulk
        // Enqueues a background job that fetches recipient emails from Supabase and sends the HTML email.
        [HttpPost("send-bulk")]
        public IActionResult SendBulk([FromBody] SendBulkEmailRequest request)
        {
            if (request.UserIds is null || request.UserIds.Count == 0)
                return BadRequest("At least one user id is required.");

            if (string.IsNullOrWhiteSpace(request.Subject) || string.IsNullOrWhiteSpace(request.HtmlBody))
                return BadRequest("Subject and HtmlBody are required.");

            var jobId = BackgroundJob.Enqueue<EmailJob>(
                job => job.SendBulkAsync(request.UserIds, request.Subject, request.HtmlBody));

            return Accepted(new { jobId, queued = request.UserIds.Count });
        }
    }
}
