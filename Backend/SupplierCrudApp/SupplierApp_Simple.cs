using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace SupplierApp
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = "";
        public string ContactPerson { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string City { get; set; } = "";
        public string Country { get; set; } = "";
        public decimal CreditLimit { get; set; }
        public bool IsActive { get; set; }
    }

    public class SupplierDbContext : DbContext
    {
        public DbSet<Supplier> Suppliers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("YOUR_AZURE_SQL_CONNECTION_STRING");
        }
    }

    public class SupplierUI
    {
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n--- Supplier Management ---");
                Console.WriteLine("1. Add Supplier");
                Console.WriteLine("2. Display All Suppliers");
                Console.WriteLine("3. Search by City");
                Console.WriteLine("4. Update Credit Limit");
                Console.WriteLine("5. Delete Inactive Supplier");
                Console.WriteLine("6. Supplier Analysis");
                Console.WriteLine("7. Report by Country");
                Console.WriteLine("0. Exit");
                Console.Write("Enter choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1) AddSupplier();
                else if (choice == 2) DisplayAllSuppliers();
                else if (choice == 3) SearchByCity();
                else if (choice == 4) UpdateCreditLimit();
                else if (choice == 5) DeleteInactiveSupplier();
                else if (choice == 6) ShowAnalysis();
                else if (choice == 7) ShowReportByCountry();
                else if (choice == 0) break;
                else Console.WriteLine("Invalid choice.");
            }
        }

        public void AddSupplier()
        {
            using (var dbContext = new SupplierDbContext())
            {
                Supplier supplier = new Supplier();

                Console.Write("Supplier name: ");
                supplier.SupplierName = Console.ReadLine() ?? "";
                Console.Write("Contact person: ");
                supplier.ContactPerson = Console.ReadLine() ?? "";
                Console.Write("Email: ");
                supplier.Email = Console.ReadLine() ?? "";
                Console.Write("Phone: ");
                supplier.Phone = Console.ReadLine() ?? "";
                Console.Write("City: ");
                supplier.City = Console.ReadLine() ?? "";
                Console.Write("Country: ");
                supplier.Country = Console.ReadLine() ?? "";
                Console.Write("Credit limit: ");
                supplier.CreditLimit = Convert.ToDecimal(Console.ReadLine());
                Console.Write("Is active? (true/false): ");
                supplier.IsActive = Convert.ToBoolean(Console.ReadLine());

                dbContext.Suppliers.Add(supplier);
                dbContext.SaveChanges();
                Console.WriteLine("Supplier added.");
            }
        }

        public void DisplayAllSuppliers()
        {
            using (var dbContext = new SupplierDbContext())
            {
                var suppliers = dbContext.Suppliers.ToList();

                foreach (var supplier in suppliers)
                {
                    Console.WriteLine($"{supplier.SupplierId} | {supplier.SupplierName} | {supplier.City} | {supplier.Country} | {supplier.CreditLimit} | Active: {supplier.IsActive}");
                }
            }
        }

        public void SearchByCity()
        {
            using (var dbContext = new SupplierDbContext())
            {
                Console.Write("Enter city: ");
                string city = Console.ReadLine() ?? "";

                var suppliers = dbContext.Suppliers.Where(s => s.City == city).ToList();

                foreach (var supplier in suppliers)
                {
                    Console.WriteLine($"{supplier.SupplierId} | {supplier.SupplierName} | {supplier.City} | {supplier.Country}");
                }
            }
        }

        public void UpdateCreditLimit()
        {
            using (var dbContext = new SupplierDbContext())
            {
                Console.Write("Enter supplier ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                var supplier = dbContext.Suppliers.Find(id);

                if (supplier != null)
                {
                    Console.Write("Enter new credit limit: ");
                    supplier.CreditLimit = Convert.ToDecimal(Console.ReadLine());
                    dbContext.SaveChanges();
                    Console.WriteLine("Credit limit updated.");
                }
                else
                {
                    Console.WriteLine("Supplier not found.");
                }
            }
        }

        public void DeleteInactiveSupplier()
        {
            using (var dbContext = new SupplierDbContext())
            {
                Console.Write("Enter supplier ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                var supplier = dbContext.Suppliers.Find(id);

                if (supplier != null && supplier.IsActive == false)
                {
                    dbContext.Suppliers.Remove(supplier);
                    dbContext.SaveChanges();
                    Console.WriteLine("Supplier deleted.");
                }
                else
                {
                    Console.WriteLine("Supplier not found or is active.");
                }
            }
        }

        public void ShowAnalysis()
        {
            using (var dbContext = new SupplierDbContext())
            {
                var suppliers = dbContext.Suppliers.ToList();

                Console.WriteLine("Total suppliers: " + suppliers.Count);
                Console.WriteLine("Active suppliers: " + suppliers.Count(s => s.IsActive));

                if (suppliers.Count > 0)
                {
                    Console.WriteLine("Average credit limit: " + suppliers.Average(s => s.CreditLimit));

                    var highest = suppliers.OrderByDescending(s => s.CreditLimit).First();
                    Console.WriteLine("Highest credit limit: " + highest.SupplierName + " - " + highest.CreditLimit);
                }
            }
        }

        public void ShowReportByCountry()
        {
            using (var dbContext = new SupplierDbContext())
            {
                var suppliers = dbContext.Suppliers.ToList();

                foreach (var supplier in suppliers)
                {
                    Console.WriteLine($"{supplier.SupplierName} | {supplier.Country} | Credit limit: {supplier.CreditLimit}");
                }
            }
        }
    }

    public class Program
    {
        public static void Main()
        {
            SupplierUI ui = new SupplierUI();
            ui.Run();
        }
    }
}
