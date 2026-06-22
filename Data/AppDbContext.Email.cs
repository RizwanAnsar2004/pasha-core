using Microsoft.EntityFrameworkCore;
using Pasha_Core.Models;

namespace Pasha_Core.Data;

// Hand-written partial — kept separate from the scaffolded AppDbContext.cs so a
// re-scaffold won't clobber it. Maps email_recipients via data annotations.
public partial class AppDbContext
{
    public virtual DbSet<EmailRecipient> EmailRecipients { get; set; } = null!;
}
