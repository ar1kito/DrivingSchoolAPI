using DrivingSchoolAPI.Domain.LicenceCourses;
using DrivingSchoolAPI.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchoolAPI.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    public DbSet<LicenceCourse> LicenceCourses { get; set; }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<LicenceCourse>(e =>
        {
            e.Property(x => x.CourseName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Category).HasConversion<string>().HasMaxLength(10);
            e.HasIndex(x => x.CourseName).IsUnique();
        });
        b.Entity<User>(e =>
        {
            e.Property(u => u.Email)
                .HasConversion(
                    email => email.Value,                   
                    value => Email.Create(value).Value!)     
                .HasMaxLength(Email.MaxLength)
                .IsRequired();

            e.HasIndex(u => u.Email).IsUnique();

            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            e.Property(u => u.Username).HasMaxLength(100).IsRequired();
        });
    }
}