using Microsoft.EntityFrameworkCore;
using Pasha_Core.Data;

namespace Pasha_Core.Services
{
    // Runs inside a Hangfire background job. Resolves AppDbContext + EmailService from DI.
    public class EmailJob
    {
        private readonly AppDbContext _db;
        private readonly EmailService _email;
        private readonly ILogger<EmailJob> _logger;

        public EmailJob(AppDbContext db, EmailService email, ILogger<EmailJob> logger)
        {
            _db = db;
            _email = email;
            _logger = logger;
        }

        // userIds -> look up their emails in Supabase (profiles) -> send the HTML email to each.
        public async Task SendBulkAsync(List<Guid> userIds, string subject, string htmlBody)
        {
            var recipients = await _db.Profiles
                .Where(p => userIds.Contains(p.Id) && p.Email != null)
                .Select(p => new { p.Id, p.Email })
                .ToListAsync();

            _logger.LogInformation("EmailJob: sending '{Subject}' to {Count} recipient(s).", subject, recipients.Count);

            foreach (var r in recipients)
            {
                try
                {
                    _email.SendEmail(new EmailNotification
                    {
                        EmailSubject = subject,
                        EmailBody = htmlBody,
                        SentToEmail = r.Email!,
                        UserId = null,
                    });
                }
                catch (Exception ex)
                {
                    // Don't let one bad address abort the whole batch.
                    _logger.LogError(ex, "EmailJob: failed to send to {Email} (user {Id}).", r.Email, r.Id);
                }
            }
        }

        // Sends pre-rendered emails (subject + HTML already substituted by Next.js)
        // and flips each email_recipients row to sent/failed.
        public async Task SendRenderedAsync(List<RenderedRecipient> items)
        {
            foreach (var item in items)
            {
                string? error = null;
                try
                {
                    _email.SendInternalEmail(new EmailOptions
                    {
                        SentTo = item.Email,
                        Subject = item.Subject,
                        Body = item.Html,
                    });
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    _logger.LogError(ex, "EmailJob: failed to send to {Email} (recipient {Id}).", item.Email, item.RecipientId);
                }

                var row = await _db.EmailRecipients.FirstOrDefaultAsync(r => r.Id == item.RecipientId);
                if (row != null)
                {
                    row.Status = error == null ? "sent" : "failed";
                    row.Error = error;
                    row.SentAt = error == null ? DateTime.UtcNow : null;
                    await _db.SaveChangesAsync();
                }
            }
        }
    }

    // Hangfire-serialized job argument. Simple POCO so it round-trips through
    // Hangfire's JSON storage cleanly.
    public class RenderedRecipient
    {
        public Guid RecipientId { get; set; }
        public string Email { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Html { get; set; } = "";
    }
}
