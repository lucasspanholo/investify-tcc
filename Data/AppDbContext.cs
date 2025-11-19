using investify.Models;
using Microsoft.EntityFrameworkCore;

namespace investify.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Idea> Ideas { get; set; }
    public DbSet<Proposal> Proposals { get; set; }
    public DbSet<NegotiationMessage> NegotiationMessages { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<PitchVideo> PitchVideos { get; set; }
    public DbSet<PitchAttachment> PitchAttachments { get; set; }
    public DbSet<PitchQuestion> PitchQuestions { get; set; }
    public DbSet<PitchResponse> PitchResponses { get; set; }
    public DbSet<PitchComment> PitchComments { get; set; }
    public DbSet<PartnerProgram> PartnerPrograms { get; set; }
    public DbSet<IdeaProgram> IdeaPrograms { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<NotificationPreference> NotificationPreferences { get; set; }
    public DbSet<Meeting> Meetings { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Payment> Payments { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Idea>()
            .Property(i => i.Name)
            .IsRequired();

        modelBuilder.Entity<Idea>()
            .HasOne(i => i.Owner)
            .WithMany(u => u.Ideas)
            .HasForeignKey(i => i.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Proposal>()
            .HasOne(p => p.Idea)
            .WithMany(i => i.Proposals)
            .HasForeignKey(p => p.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Proposal>()
            .HasOne(p => p.Investor)
            .WithMany(u => u.Proposals)
            .HasForeignKey(p => p.InvestorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<NegotiationMessage>()
            .HasOne<Proposal>()
            .WithMany(p => p.NegotiationMessages)
            .HasForeignKey(m => m.ProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NegotiationMessage>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Contract>()
            .HasOne<Proposal>()
            .WithOne(p => p.Contract)
            .HasForeignKey<Contract>(c => c.ProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Transaction>()
            .HasOne<Proposal>()
            .WithOne(p => p.Transaction)
            .HasForeignKey<Transaction>(t => t.ProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PitchVideo>()
            .HasOne<Idea>()
            .WithMany(i => i.PitchVideos)
            .HasForeignKey(v => v.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PitchAttachment>()
            .HasOne<Idea>()
            .WithMany(i => i.PitchAttachments)
            .HasForeignKey(a => a.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PitchQuestion>()
            .HasOne<Idea>()
            .WithMany(i => i.PitchQuestions)
            .HasForeignKey(q => q.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PitchResponse>()
            .HasOne<Idea>()
            .WithMany()
            .HasForeignKey(r => r.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PitchResponse>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(r => r.InvestorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PitchResponse>()
            .HasOne<PitchQuestion>()
            .WithMany()
            .HasForeignKey(r => r.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PitchComment>()
            .HasOne<Idea>()
            .WithMany(i => i.PitchComments)
            .HasForeignKey(c => c.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PitchComment>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(c => c.InvestorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PartnerProgram>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IdeaProgram>()
            .HasOne<Idea>()
            .WithMany(i => i.IdeaPrograms)
            .HasForeignKey(ip => ip.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IdeaProgram>()
            .HasOne<PartnerProgram>()
            .WithMany(p => p.IdeaPrograms)
            .HasForeignKey(ip => ip.ProgramId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IdeaProgram>()
            .HasIndex(ip => new { ip.IdeaId, ip.ProgramId })
            .IsUnique();

        modelBuilder.Entity<Report>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(r => r.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notification>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<NotificationPreference>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<NotificationPreference>()
            .HasIndex(p => p.UserId)
            .IsUnique();

        modelBuilder.Entity<Meeting>()
            .HasOne<Idea>()
            .WithMany()
            .HasForeignKey(m => m.IdeaId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Meeting>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(m => m.InvestorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Meeting>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(m => m.EntrepreneurId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Subscription>()
            .HasOne<User>()
            .WithMany(u => u.Subscriptions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Subscription>()
            .HasOne<Plan>()
            .WithMany()
            .HasForeignKey(s => s.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne<Subscription>()
            .WithMany()
            .HasForeignKey(p => p.SubscriptionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}