using IARMA.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IARMA.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.Token).IsRequired().HasMaxLength(512);
        builder.Property(x => x.Expires).IsRequired();
        builder.Property(x => x.Created).IsRequired();
        builder.Property(x => x.CreatedByIp).HasMaxLength(100);
        builder.Property(x => x.Revoked);
        builder.Property(x => x.RevokedByIp).HasMaxLength(100);
        builder.Property(x => x.ReplacedByToken).HasMaxLength(512);

        // relationships
        builder.HasOne(x => x.User)
         .WithMany(u => u.RefreshTokens)
         .HasForeignKey(x => x.UserId)
         .OnDelete(DeleteBehavior.Cascade);

        // indexes
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.Token).IsUnique();     
        builder.HasIndex(x => new { x.UserId, x.Token }); 
    }
}
