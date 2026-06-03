using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Cheking> ChekingAccounts { get; set; }
        public DbSet<Saving> SavingAccounts { get; set; }
        public DbSet<Joint> JointAccounts { get; set; }
        public DbSet<Student> StudentAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }    
        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Account>().UseTptMappingStrategy();

            modelBuilder.Entity<Account>(e =>
            {
                e.HasKey(a => a.Id);
                e.Property(a => a.Number).IsRequired().HasMaxLength(20);
                e.Property(a => a.Password).IsRequired().HasMaxLength(255);
                e.Property(a => a.Agency).IsRequired().HasMaxLength(10);

                e.HasOne(a => a.User)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.UserId);

                e.HasMany(a => a.Transactions)
                .WithOne(t => t.Account)
                .HasForeignKey(t => t.AccountId);
            });

            modelBuilder.Entity<Card>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.Number).IsRequired().HasMaxLength(16);
                e.Property(c => c.Pin).IsRequired().HasMaxLength(255);

                e.HasOne(c => c.Account)
                 .WithMany()
                 .HasForeignKey(c => c.AccountId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Joint>(e =>
            {
                e.HasMany(j => j.Cards) 
                 .WithOne()
                 .HasForeignKey(c => c.AccountId);

                e.HasMany(j => j.Holders)
                 .WithMany()
                 .UsingEntity(j => j.ToTable("JointHolders"));
            });

            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(u => u.Id);
                e.HasIndex(u => u.Cpf).IsUnique();
                e.HasIndex(u => u.Email).IsUnique();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
