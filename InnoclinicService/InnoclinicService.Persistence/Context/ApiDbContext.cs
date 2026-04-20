
using InnoclinicService.Application.Interfaces;
using InnoclinicService.Domain.Common;
using InnoclinicService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicService.Persistence.Context;

public class ApiDbContext : DbContext, IApiDbContext
{
    public ApiDbContext() : base() { }
    public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql();
    }

    public DbSet<Specialization> Specializations { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Role> Roles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Specialization>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .HasMaxLength(150);

            entity.Property(e => e.Description)
                .HasMaxLength(650);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_DoctorSpecializations_Id");
        });

        modelBuilder.Entity<User>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Role>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<UserRole>().ToTable(t => t.ExcludeFromMigrations());

        base.OnModelCreating(modelBuilder);
    }
}
