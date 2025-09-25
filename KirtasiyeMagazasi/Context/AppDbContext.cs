using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KirtasiyeMagazasi.Models;
using Microsoft.EntityFrameworkCore;

namespace KirtasiyeMagazasi.Context
{
    public class AppDbContext : DbContext
    {
       public DbSet<Category> categories {  get; set; }
       public DbSet<Product> products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Kirtasiye;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }
    }
}
