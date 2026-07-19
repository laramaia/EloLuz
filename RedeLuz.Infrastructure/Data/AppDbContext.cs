using Microsoft.EntityFrameworkCore;
using RedeLuz.Domain.Classrooms;
using RedeLuz.Domain.Quizzes;
using RedeLuz.Domain.Users;

namespace RedeLuz.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<AcademicProfile> AcademicProfiles => Set<AcademicProfile>();
    public DbSet<SpecialistProfile> SpecialistProfiles => Set<SpecialistProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasOne(u => u.AcademicProfile)
                .WithOne()
                .HasForeignKey<User>("AcademicProfileId");
            entity.HasOne(u => u.SpecialistProfile)
                .WithOne()
                .HasForeignKey<User>("SpecialistProfileId");
        });

        modelBuilder.Entity<Classroom>(entity =>
        {
            entity.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.OwnsMany(q => q.Options, option =>
            {
                option.WithOwner().HasForeignKey("QuizzId");
                option.Property<Guid>("Id");
                option.HasKey("Id");
            });
        });
    }
}