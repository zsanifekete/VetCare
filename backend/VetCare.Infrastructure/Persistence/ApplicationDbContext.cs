
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetCare.Infrastructure.Identity;
using VetCare.Domain.Entities;
using VetCare.Infrastructure.Persistence.Configurations;

namespace VetCare.Infrastructure.Persistence;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Pet> Pets => Set<Pet>();

    public DbSet<Examination> Examinations => Set<Examination>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new PetConfiguration());
        modelBuilder.ApplyConfiguration(new ExaminationConfiguration());
    }
}
