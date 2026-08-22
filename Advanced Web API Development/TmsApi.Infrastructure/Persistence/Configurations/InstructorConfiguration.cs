using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Identity;

namespace TmsApi.Infrastructure.Persistence;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.EmployeeNumber)
               .IsRequired()
               .HasMaxLength(20);

        builder.HasIndex(i => i.EmployeeNumber)
               .IsUnique();

        builder.Property(i => i.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(i => i.Department)
               .HasMaxLength(100);

        builder.HasOne<TmsUser>()
               .WithOne(u => u.Instructor)
               .HasForeignKey<Instructor>(i => i.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
