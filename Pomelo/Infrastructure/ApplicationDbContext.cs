using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Pomelo.Domain.Entities;

namespace Pomelo.Infrastructure
{
    public class ApplicationDbContext : IdentityDbContext<AppUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Domain.Entities.Pomelo> Pomelos
        {
            get; set;
        }
        public DbSet<Wedge> Wedges
        {
            get; set;
        }
        public DbSet<Picker> Pickers
        {
            get; set;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Konfigurace pro vazbu 1:1 mezi AppUser a Picker
            builder.Entity<Picker>()
                .HasOne(p => p.AppUser)
                .WithOne(u => u.PickerProfile!)
                .HasForeignKey<Picker>(p => p.Id)
                .IsRequired();

            // Konfigurace pro Wedge:
            builder.Entity<Wedge>()
                .HasOne(w => w.Picker)
                .WithMany(p => p.Wedges)
                .HasForeignKey(w => w.PickerId)
                .IsRequired(false);
        }
    }
}