using Microsoft.AspNetCore.Identity; 
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq; 

namespace QuanLyCongViecCaNhan.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser> 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<QuanLyCongViecCaNhan.Models.Task> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var identityEntities = builder.Model.GetEntityTypes()
                .Where(e => typeof(IdentityUser).IsAssignableFrom(e.ClrType) ||
                            typeof(IdentityRole).IsAssignableFrom(e.ClrType) ||
                            typeof(IdentityUserClaim<string>).IsAssignableFrom(e.ClrType) ||
                            typeof(IdentityUserRole<string>).IsAssignableFrom(e.ClrType) ||
                            typeof(IdentityUserLogin<string>).IsAssignableFrom(e.ClrType) ||
                            typeof(IdentityUserToken<string>).IsAssignableFrom(e.ClrType) ||
                            typeof(IdentityRoleClaim<string>).IsAssignableFrom(e.ClrType));

            foreach (var entityType in identityEntities)
            {
                var properties = entityType.GetProperties()
                    .Where(p => p.ClrType == typeof(string) && p.GetMaxLength() == null); 
                foreach (var property in properties)
                {
                    if (property.Name == "ConcurrencyStamp") 
                    {
                        property.SetColumnType("TEXT"); 
                    }
                }
            }

            builder.Entity<IdentityRole>(b =>
            {
                b.Property(r => r.ConcurrencyStamp).HasColumnType("TEXT");
            });


            builder.Entity<IdentityUser>(b =>
            {
                b.Property(u => u.ConcurrencyStamp).HasColumnType("TEXT");
           
            });

            builder.Entity<IdentityUserToken<string>>(b =>
            {
           
            });


        }
    }
}