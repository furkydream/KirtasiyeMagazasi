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
    public class CategoryRepo : GenericRepo<Category>, ICategoryRepo
    {
        private readonly AppDbContext _appDbContext;

        public CategoryRepo(AppDbContext context) : base(context)
        {
            _appDbContext = context;
        }

        

        public ICollection<Category> GetByName(string name)
        {
            return _appDbContext.categories.Where(x=>x.Name.ToLower() == name).ToList();
        }

        
    }
}
