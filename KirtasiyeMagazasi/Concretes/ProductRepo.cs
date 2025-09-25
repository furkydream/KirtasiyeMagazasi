using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KirtasiyeMagazasi.Context;
using KirtasiyeMagazasi.Contracts;
using KirtasiyeMagazasi.Models;

namespace KirtasiyeMagazasi.Concretes
{
    public class ProductRepo : GenericRepo<Product>, IproductRepo
    {
        private readonly AppDbContext _appDbContext;
        public ProductRepo(AppDbContext context) : base(context)
        {
            _appDbContext = context;
        }

        public ICollection<Product> GetProductName(string name)
        {
            return _appDbContext.products.Where(x => x.Name.ToLower() == name).ToList();
        }
    }
}
