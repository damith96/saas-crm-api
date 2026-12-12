using Microsoft.EntityFrameworkCore;
using VertexCRM.Interfaces;
using VertexCRM.Entities;

namespace VertexCRM.Data;

public class ApplicationDbContext : DbContext
{
    private readonly ITenantContext _tenantContext;


    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantContext tenantContext)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<UserCompany> UserCompanies => Set<UserCompany>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Deal> Deals => Set<Deal>();
    public DbSet<CrmTask> Tasks => Set<CrmTask>();
    public DbSet<Activity> Activities => Set<Activity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly
        );

        modelBuilder.Entity<Company>()
            .HasQueryFilter(c =>
                c.TenantId == _tenantContext.TenantId &&
                !c.IsDeleted
            );

        modelBuilder.Entity<Contact>()
            .HasQueryFilter(c =>
                c.Company.TenantId == _tenantContext.TenantId &&
                !c.Company.IsDeleted &&
                !c.IsDeleted
            );

        modelBuilder.Entity<Deal>()
            .HasQueryFilter(d =>
                d.Company.TenantId == _tenantContext.TenantId &&
                !d.Company.IsDeleted &&
                !d.IsDeleted
            );

        modelBuilder.Entity<CrmTask>()
        .HasQueryFilter(t =>
            t.Company.TenantId == _tenantContext.TenantId &&
            !t.Company.IsDeleted &&
            !t.IsDeleted);

        modelBuilder.Entity<Activity>()
        .HasQueryFilter(a =>
            a.Company.TenantId == _tenantContext.TenantId &&
            !a.Company.IsDeleted &&
            !a.IsDeleted);

    }
}
