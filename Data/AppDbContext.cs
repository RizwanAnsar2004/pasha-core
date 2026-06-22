using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Pasha_Core.Models;

namespace Pasha_Core.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdminUser> AdminUsers { get; set; }

    public virtual DbSet<ApplicationDraft> ApplicationDrafts { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<CommitteeActivity> CommitteeActivities { get; set; }

    public virtual DbSet<Databank> Databanks { get; set; }

    public virtual DbSet<DatabankStat> DatabankStats { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<FeaturedStartup> FeaturedStartups { get; set; }

    public virtual DbSet<FeaturedStartupSetting> FeaturedStartupSettings { get; set; }

    public virtual DbSet<FormField> FormFields { get; set; }

    public virtual DbSet<FormSection> FormSections { get; set; }

    public virtual DbSet<OptionList> OptionLists { get; set; }

    public virtual DbSet<Profile> Profiles { get; set; }

    public virtual DbSet<Submission> Submissions { get; set; }

    public virtual DbSet<SubmissionStat> SubmissionStats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("auth", "aal_level", new[] { "aal1", "aal2", "aal3" })
            .HasPostgresEnum("auth", "code_challenge_method", new[] { "s256", "plain" })
            .HasPostgresEnum("auth", "factor_status", new[] { "unverified", "verified" })
            .HasPostgresEnum("auth", "factor_type", new[] { "totp", "webauthn", "phone" })
            .HasPostgresEnum("auth", "oauth_authorization_status", new[] { "pending", "approved", "denied", "expired" })
            .HasPostgresEnum("auth", "oauth_client_type", new[] { "public", "confidential" })
            .HasPostgresEnum("auth", "oauth_registration_type", new[] { "dynamic", "manual" })
            .HasPostgresEnum("auth", "oauth_response_type", new[] { "code" })
            .HasPostgresEnum("auth", "one_time_token_type", new[] { "confirmation_token", "reauthentication_token", "recovery_token", "email_change_token_new", "email_change_token_current", "phone_change_token" })
            .HasPostgresEnum("founder_gender", new[] { "male", "female", "prefer_not_to_say", "other" })
            .HasPostgresEnum("founding_team_composition", new[] { "all_male", "mixed", "all_female" })
            .HasPostgresEnum("outreach_status", new[] { "not_contacted", "invited", "responded", "submitted", "declined" })
            .HasPostgresEnum("realtime", "action", new[] { "INSERT", "UPDATE", "DELETE", "TRUNCATE", "ERROR" })
            .HasPostgresEnum("realtime", "equality_op", new[] { "eq", "neq", "lt", "lte", "gt", "gte", "in" })
            .HasPostgresEnum("startup_stage", new[] { "ideation", "dev_launch", "early", "growth" })
            .HasPostgresEnum("storage", "buckettype", new[] { "STANDARD", "ANALYTICS", "VECTOR" })
            .HasPostgresEnum("submission_status", new[] { "pending", "approved", "rejected", "watchlist", "submitted", "needs_update" })
            .HasPostgresEnum("vetting_tier", new[] { "featured", "listed", "watchlist", "excluded" })
            .HasPostgresExtension("extensions", "pg_stat_statements")
            .HasPostgresExtension("extensions", "pgcrypto")
            .HasPostgresExtension("extensions", "uuid-ossp")
            .HasPostgresExtension("vault", "supabase_vault");

        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.HasKey(e => e.Email).HasName("admin_users_pkey");

            entity.Property(e => e.AddedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Org).HasDefaultValueSql("''::text");
        });

        modelBuilder.Entity<ApplicationDraft>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("application_drafts_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.ConsentAt).HasComment("When the applicant accepted the terms/privacy/data-usage agreement at registration.");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Data).HasDefaultValueSql("'{}'::jsonb");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.Submission).WithMany(p => p.ApplicationDrafts)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("application_drafts_submission_id_fkey");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("audit_log_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("uuid_generate_v4()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");

            entity.HasOne(d => d.Actor).WithMany(p => p.AuditLogs).HasConstraintName("audit_log_actor_id_fkey");
        });

        modelBuilder.Entity<CommitteeActivity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("committee_activities_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Status).HasDefaultValueSql("'published'::text");
        });

        modelBuilder.Entity<Databank>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("databank_pkey");

            entity.HasIndex(e => e.PashaVerified, "databank_pasha_verified_idx").HasFilter("(pasha_verified = true)");

            entity.HasIndex(e => e.CurrentRevenue, "databank_revenue_idx")
                .IsDescending()
                .HasNullSortOrder(new[] { NullSortOrder.NullsLast });

            entity.Property(e => e.Id).HasDefaultValueSql("uuid_generate_v4()");
            entity.Property(e => e.Answers)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasComment("Dynamic application-form field values (field_key → value), mirrored from submissions.answers on approval. Powers the public profile's richer sections.");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Fundraising).HasComment("Fundraising badge — startup is currently raising. Set from the submission on approval.");
            entity.Property(e => e.Hiring).HasComment("Hiring badge — startup is currently hiring. Set from the submission on approval.");
            entity.Property(e => e.Source).HasDefaultValueSql("'startupconnect'::text");
            entity.Property(e => e.WomenLed).HasComment("Women-led badge — opt-in (spec §9). Set from the submission on approval.");

            entity.HasOne(d => d.TaggedSubmission).WithMany(p => p.Databanks)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("databank_tagged_submission_id_fkey");
        });

        modelBuilder.Entity<DatabankStat>(entity =>
        {
            entity.ToView("databank_stats");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("events_pkey");

            entity.ToTable("events", tb => tb.HasComment("PSEC events — webinars and seminars managed by admins."));

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.About).HasDefaultValueSql("''::text");
            entity.Property(e => e.AgendaItems)
                .HasDefaultValueSql("'[]'::jsonb")
                .HasComment("Array of {time, title, tag} for the agenda.");
            entity.Property(e => e.AudienceItems)
                .HasDefaultValueSql("'[]'::jsonb")
                .HasComment("Array of {title, subtitle} for Who Should Attend.");
            entity.Property(e => e.CapacityNote).HasDefaultValueSql("''::text");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.EndTime).HasDefaultValueSql("'17:00'::text");
            entity.Property(e => e.EntryType).HasDefaultValueSql("'free'::text");
            entity.Property(e => e.EventType).HasDefaultValueSql("'seminar'::text");
            entity.Property(e => e.ExpectedAttendees).HasDefaultValueSql("''::text");
            entity.Property(e => e.Format).HasDefaultValueSql("'in_person'::text");
            entity.Property(e => e.Location).HasDefaultValueSql("''::text");
            entity.Property(e => e.Organizer).HasDefaultValueSql("'P@SHA Committee'::text");
            entity.Property(e => e.Partners)
                .HasDefaultValueSql("'[]'::jsonb")
                .HasComment("Array of partner name strings.");
            entity.Property(e => e.RegistrationStatus).HasDefaultValueSql("'open'::text");
            entity.Property(e => e.Speakers)
                .HasDefaultValueSql("'[]'::jsonb")
                .HasComment("Array of {name, role, topic} for featured speakers.");
            entity.Property(e => e.StartTime).HasDefaultValueSql("'09:00'::text");
            entity.Property(e => e.Status).HasDefaultValueSql("'draft'::text");
            entity.Property(e => e.Summary).HasDefaultValueSql("''::text");
            entity.Property(e => e.Timezone).HasDefaultValueSql("'PKT'::text");
            entity.Property(e => e.Venue).HasDefaultValueSql("''::text");
        });

        modelBuilder.Entity<FeaturedStartup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("featured_startups_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FeaturedFrom).HasDefaultValueSql("now()");

            entity.HasOne(d => d.Databank).WithOne(p => p.FeaturedStartup).HasConstraintName("featured_startups_databank_id_fkey");
        });

        modelBuilder.Entity<FeaturedStartupSetting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("featured_startup_settings_pkey");

            entity.Property(e => e.Id).HasDefaultValue(true);
            entity.Property(e => e.AutoRotate).HasDefaultValue(true);
            entity.Property(e => e.ShowOnDirectory).HasDefaultValue(true);
            entity.Property(e => e.ShowOnHomepage).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<FormField>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("form_fields_pkey");

            entity.HasIndex(e => new { e.ParentFieldId, e.FieldKey }, "form_fields_parent_key_idx")
                .IsUnique()
                .HasFilter("(parent_field_id IS NOT NULL)");

            entity.HasIndex(e => new { e.SectionId, e.FieldKey }, "form_fields_section_key_idx")
                .IsUnique()
                .HasFilter("(parent_field_id IS NULL)");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Validation).HasDefaultValueSql("'{}'::jsonb");
            entity.Property(e => e.Visible).HasDefaultValue(true);

            entity.HasOne(d => d.ParentField).WithMany(p => p.InverseParentField)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("form_fields_parent_field_id_fkey");

            entity.HasOne(d => d.Section).WithMany(p => p.FormFields).HasConstraintName("form_fields_section_id_fkey");
        });

        modelBuilder.Entity<FormSection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("form_sections_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FormKey)
                .HasDefaultValueSql("'application'::text")
                .HasComment("Which form this section belongs to: 'application' (post-login apply form) or 'registration' (sign-up). The builder edits each form independently.");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Step).HasDefaultValue(1);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<OptionList>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("option_lists_pkey");

            entity.ToTable("option_lists", tb => tb.HasComment("Admin-managed reusable choice lists. A row whose name matches a code list in src/lib/options.ts overrides it at render time."));

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Items).HasDefaultValueSql("'[]'::jsonb");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("profiles_pkey");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.Role).HasDefaultValueSql("'reviewer'::text");
        });

        modelBuilder.Entity<Submission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("submissions_pkey");

            entity.HasIndex(e => e.Founders, "submissions_founders_gin_idx").HasMethod("gin");

            entity.Property(e => e.Id).HasDefaultValueSql("uuid_generate_v4()");
            entity.Property(e => e.Answers)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasComment("Values for admin-defined form fields that have no column_map. Keyed by field_key. Mapped/core fields still write to their dedicated columns.");
            entity.Property(e => e.CompletionScore).HasComment("Profile completion percentage (spec §12 ladder: 25/50/75/90/100) computed from the application data at submit time.");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.FacebookOptin).HasDefaultValue(false);
            entity.Property(e => e.Founders).HasDefaultValueSql("'[]'::jsonb");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.UserId).HasComment("The applicant (auth.users) who submitted this application. Null for rows created before applicant accounts or entered directly by admins.");
            entity.Property(e => e.WhatsappOptin).HasDefaultValue(false);
        });

        modelBuilder.Entity<SubmissionStat>(entity =>
        {
            entity.ToView("submission_stats");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
