using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Identity;

namespace TmsApi.Infrastructure.Persistence;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
       public void Configure(EntityTypeBuilder<Student> builder)
       {
              builder.HasKey(s => s.Id);

              builder.Property<DateTime>("LastUpdated");

              builder.Property(s => s.RegistrationNumber)
                     .IsRequired()
                     .HasMaxLength(20);

              builder.HasIndex(s => s.RegistrationNumber)
                     .IsUnique();

              builder.Property(s => s.Name)
                     .IsRequired()
                     .HasMaxLength(100);

              builder.Property(s => s.GPA)
                     .HasPrecision(3, 2);

              builder.HasMany(s => s.Enrollments)
                     .WithOne(e => e.Student)
                     .HasForeignKey(e => e.StudentId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasOne<TmsUser>()
                     .WithOne(u => u.Student)
                     .HasForeignKey<Student>(s => s.UserId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.Property(s => s.Version).IsRowVersion();

              builder.HasQueryFilter(s => !s.IsDeleted);
       }
}