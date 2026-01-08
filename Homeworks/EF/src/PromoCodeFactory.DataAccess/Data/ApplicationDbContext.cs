using Microsoft.EntityFrameworkCore;
using PromoCodeFactory.Core.Domain.Administration;
using PromoCodeFactory.Core.Domain.PromoCodeManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace PromoCodeFactory.DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
            /// вынес в Startup, чтобы не при каждом запросе удалять базу, а топько при старте приложения
            //Database.EnsureDeleted();
            //Database.EnsureCreated();           
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Preference> Preferences { get; set; }

        public DbSet<PromoCode> PromoCodes { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<Customer> Customers { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                //optionsBuilder.UseSqlite("Data Source=promocodefactory.db", b => b.MigrationsAssembly("PromoCodeFactory.WebHost"));
                optionsBuilder.UseSqlite("Data Source=promocodefactory.db");
            }
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {                        
            modelBuilder.Entity<Role>()
                .HasMany<Employee>(r => r.Employees)
                .WithOne(e => e.Role)
                .HasForeignKey(e => e.RoleId);

            modelBuilder.Entity<PromoCode>()
                .HasOne<Preference>(pc => pc.Preference)
                .WithMany(p => p.PromoCodes)
                .HasForeignKey(pc => pc.PreferenceId);

            modelBuilder.Entity<PromoCode>()
                .HasOne<Employee>(pc => pc.PartnerManager)
                .WithMany(e => e.PromoCodes)
                .HasForeignKey(pc => pc.PartnerManagerId);
            modelBuilder.Entity<PromoCode>()
                .HasOne<Customer>(pc => pc.Customer)
                .WithMany(c => c.PromoCodes)
                .HasForeignKey(pc => pc.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Customer>()
                .HasMany<Preference>(c => c.Preferences)
                .WithMany(p => p.Customers)
                .UsingEntity(j => {
                    j.ToTable("CustomerPreference");
                    j.HasData(
                        FakeDataFactory.Customers.SelectMany(c => c.Preferences, (c, p) => new 
                        {
                            CustomersId = c.Id,
                            PreferencesId = p.Id
                        }).Where(cp => cp.PreferencesId != Guid.Empty)
                    );
                });
           
            modelBuilder.Entity<Role>().HasData(
                FakeDataFactory.Roles.Select(x => new { 
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description
                })                            
            );

           
            modelBuilder.Entity<Employee>().HasData(
                FakeDataFactory.Employees.Select(x => new {
                    Id = x.Id,
                    Email = x.Email,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    RoleId = x.RoleId,
                    AppliedPromocodesCount = x.AppliedPromocodesCount
                })
            );

            modelBuilder.Entity<Preference>().HasData(
                FakeDataFactory.Preferences.Select(x => new {
                    Id = x.Id,
                    Name = x.Name
                })
            );

            modelBuilder.Entity<Customer>().HasData(
                FakeDataFactory.Customers.Select(x => new {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email                   
                })
            );
           
            base.OnModelCreating(modelBuilder);
        }


    }
}
