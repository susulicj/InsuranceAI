using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using InsuranceAI.Domain.Entities;

namespace InsuranceAI.Infrastructure.Data;

public class AppDbContext
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<InsurancePolicy> InsurancePolicies { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<DocumentChunk> DocumentChunks { get; set; }
    public DbSet<DocumentPage> DocumentPages { get; set; }
    public DbSet<MessageSource> MessageSources => Set<MessageSource>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>().ToTable("Users");

        builder.Entity<MessageSource>(entity =>
        {
            entity.HasKey(ms => ms.Id);

            entity.HasOne(ms => ms.Message)
                .WithMany(m => m.Sources)
                .HasForeignKey(ms => ms.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ms => ms.DocumentChunk)
                .WithMany(dc => dc.MessageSources)
                .HasForeignKey(ms => ms.DocumentChunkId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(ms => ms.MessageId);
        });
    }
}