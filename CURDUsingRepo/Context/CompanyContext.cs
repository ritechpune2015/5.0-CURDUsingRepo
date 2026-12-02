using CURDUsingRepo.Models;
using Microsoft.EntityFrameworkCore;

namespace CURDUsingRepo.Context
{
    public class CompanyContext:DbContext
    {
        public CompanyContext(DbContextOptions<CompanyContext> opt):base(opt)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
               new Category { CategoryID = 1, CategoryName = "Home Applicances" },
               new Category { CategoryID = 2, CategoryName = "Computer" },
                new Category { CategoryID = 3, CategoryName = "Stationary" }
            );

            modelBuilder.Entity<Product>().HasData(
                 new Product() { ProductID = 1, ProductName = "Mouse", MfgName = "Logitech", Price = 550, CategoryID = 2 },
                 new Product()
                 {
                     ProductID = 2,
                     ProductName = "Keyboard",
                     MfgName = "Logitech",
                     Price = 750,
                     CategoryID = 2
                 },
                 new Product()
                 {
                     ProductID = 3,
                     ProductName = "Washing Machie",
                     MfgName = "LG",
                     Price = 65000,
                     CategoryID = 1
                 }
                 );
                    
        }
        public DbSet<Category>  Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
