using BankSystem.Data;
using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using BankDbContext context = new BankDbContext();



            while (true)
            {
                Console.Clear();
                Console.WriteLine("1- Add Customer");
                Console.WriteLine("2- Open Account");
                Console.WriteLine("3- Update Account Status");
                Console.WriteLine("4- Remove Account from Customer");
                Console.WriteLine("5- List Customers");
                Console.WriteLine("0- Exit");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddCustomer(); break;
                    case "2": OpenAccount(); break;
                    case "3": UpdateAccountStatus(); break;
                    case "4": RemoveAccount(); break;
                    case "5": ListCustomers(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }

                Console.WriteLine("Press any key...");
                Console.ReadKey();
            }













        }




       static void AddCustomer()
        {
            using var context = new BankDbContext();

            var customer = new Customer();

            Console.Write("Name: ");
            customer.FullName = Console.ReadLine();

            Console.Write("National ID: ");
            customer.NationalId = Console.ReadLine();

            Console.Write("Email: ");
            customer.Email = Console.ReadLine();

            Console.Write("Phone: ");
            customer.PhoneNumber = Console.ReadLine();

            Console.Write("Address: ");
            customer.Address = Console.ReadLine();

            Console.Write("Type (Individual/Business): ");
            customer.CustomerType = Console.ReadLine();

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.WriteLine("Customer Added");
        }


        static void OpenAccount()
        {
            using var context = new BankDbContext();

            Console.Write("Account Number: ");
            int accNum = int.Parse(Console.ReadLine());

            Console.Write("Branch Id: ");
            int branchId = int.Parse(Console.ReadLine());

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            var branch = context.Branches.Find(branchId);
            var customer = context.Customers.Find(customerId);

            if (branch == null || customer == null)
            {
                Console.WriteLine("Invalid Branch or Customer");
                return;
            }

            var account = new Account
            {
                AccountNumber = accNum,
                BranchCode = branchId,
                AccountType = "Savings",
                OpeningDate = DateTime.Now,
                CurrentBalance = 0
            };

            context.Accounts.Add(account);

            context.CustomerAccounts.Add(new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accNum,
                OwnerShipStartDate = DateTime.Now,
                OwnerShipType = "Primary",
                AccountStatus = "Active"
            });

            context.SaveChanges();

            Console.WriteLine("Account Created");
        }


        static void UpdateAccountStatus()
        {
            using var context = new BankDbContext();

            Console.Write("Account Number: ");
            int accNum = int.Parse(Console.ReadLine());

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            var ca = context.CustomerAccounts
                .FirstOrDefault(x => x.AccountNumber == accNum && x.CustomerId == customerId);

            if (ca == null)
            {
                Console.WriteLine("Not found");
                return;
            }

            ca.AccountStatus = ca.AccountStatus == "Active" ? "Closed" : "Active";

            context.SaveChanges();

            Console.WriteLine("Updated");
        }


        static void RemoveAccount()
        {
            using var context = new BankDbContext();

            Console.Write("Account Number: ");
            int accNum = int.Parse(Console.ReadLine());

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            var ca = context.CustomerAccounts
                .FirstOrDefault(x => x.AccountNumber == accNum && x.CustomerId == customerId);

            if (ca == null)
            {
                Console.WriteLine("Not found");
                return;
            }

            context.CustomerAccounts.Remove(ca);
            context.SaveChanges();

            Console.WriteLine("Removed");
        }


        static void ListCustomers()
        {
            using var context = new BankDbContext();

            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"Customer: {c.FullName}");

                foreach (var ca in c.CustomerAccounts)
                {
                    Console.WriteLine($"  Account: {ca.AccountNumber} - {ca.AccountStatus}");
                }
            }
        }


    }
}
