using E_Shop.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Shop.Context
{
    public class AppDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connection = "Data Source=.; " +
                "database=Eshop;" +
                "Integrated Security=True;" +
                "Connect Timeout=30;" +
                "Encrypt=True;" +
                "Trust Server Certificate=True;";

            optionsBuilder.UseSqlServer(connection);
        }

        //  Tables = Class
        public DbSet<CustomerClass> Customers { get; set; }
        public DbSet<CategoryClass> Categories { get; set; }
        public DbSet<ProductsClass> Products { get; set; }
        public DbSet<OrderClass> Orders { get; set; }
        public DbSet<OrderItemClass> OrderItems { get; set; }
        public DbSet<ShippingAddressClass> ShippingAddresses { get; set; }
        public DbSet<PaymentInfoClass> PaymentInfos { get; set; }
        public DbSet<ReviewClass> Reviews { get; set; }

    }
}

