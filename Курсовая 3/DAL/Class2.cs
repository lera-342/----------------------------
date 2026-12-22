using System;
using System.Collections.Generic;
using System.Configuration;

using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Domain;



namespace DAL
{
    public class StContext : DbContext
    {
        


        public DbSet<CartItem> CartItem { get; set; }
        public DbSet<OrderItem> OrderItem { get; set; }
        
        public DbSet<Order> Order { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<CustomPl> CustomPl { get; set; }
        public DbSet<Pot> Pot { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Plant> Plant { get; set; }
        public DbSet<Administartor> Administartor { get; set; }
        public DbSet<Customer> Customer { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            

            if (!optionsBuilder.IsConfigured)
            {
                
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

                var config = builder.Build();
                string connectionString = config.GetConnectionString("DefaultConnection");

                optionsBuilder.UseNpgsql(connectionString);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<User>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<Customer>("Customer")
            .HasValue<Administartor>("Administrator"); 

                 modelBuilder.Entity<Product>()
            .HasDiscriminator<string>("Discriminator")
            .HasValue<Plant>("Plant")
            .HasValue<Pot>("Pot");

            
                    modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartItem>()
    .HasOne(ci => ci.Customer)
    .WithMany(c => c.CartItems) 
    .HasForeignKey(ci => ci.CustomerId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

        }

    }
}
