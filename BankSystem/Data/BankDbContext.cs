using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem.Data
{
    public class BankDbContext : DbContext
    {


        public DbSet<Manager> Managers { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=BankSystemDB;Trusted_connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Branch>()
                        .HasKey(b => b.Code);



            modelBuilder.Entity<Account>()
                        .HasKey(a => a.AccountNumber);



            modelBuilder.Entity<Transaction>()
                        .HasKey(t => t.TransactionNumber);






            modelBuilder.Entity<CustomerAccount>()
                        .HasKey(ac => new { ac.CustomerId, ac.AccountNumber });




            modelBuilder.Entity<Branch>()
                        .HasOne(b => b.Manager)
                        .WithOne(m => m.Branch)
                        .HasForeignKey<Manager>(m => m.BranchCode);




            modelBuilder.Entity<Account>()
                        .HasOne(a => a.Branch)
                        .WithMany(b => b.Accounts)
                        .HasForeignKey(a => a.BranchCode);



            modelBuilder.Entity<Transaction>()
                        .HasOne(t => t.Account)
                        .WithMany(a => a.Transactions)
                        .HasForeignKey(t => t.AccountNumber);

           
            modelBuilder.Entity<CustomerAccount>()
                        .HasOne(ca => ca.Customer)
                        .WithMany(c => c.CustomerAccounts)
                        .HasForeignKey(ca => ca.CustomerId);

           
            modelBuilder.Entity<CustomerAccount>()
                        .HasOne(ca => ca.Account)
                        .WithMany(a => a.CustomerAccounts)
                        .HasForeignKey(ca => ca.AccountNumber);





            modelBuilder.Entity<Branch>().HasData(
                new Branch
                {
                    Code = 1,
                    Name = "Main Branch",
                    Address = "Cairo",
                    PhoneNumber = "01000000000"
                }
            );

            modelBuilder.Entity<Manager>().HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Ahmed Ali",
                    Email = "ahmed@gmail.com",
                    PhoneNumber = "01111111111",
                    HireDate = new DateTime(2020, 1, 1),
                    BranchCode = 1
                }
            );









        }







    }
}
