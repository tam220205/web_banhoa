using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
namespace WebBanHoa.Models
{
    public class MyFlowerCompanydbConText : DbContext
    {
        public MyFlowerCompanydbConText() : base("FlowerCompanyDB")
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Flower_Product> Flower_Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Flower_Supplier> Flower_Suppliers { get; set; }
    }
}