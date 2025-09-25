using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KirtasiyeMagazasi.Models;

namespace KirtasiyeMagazasi.Contracts
{
    public interface ICategoryRepo : IGenericRepo<Category>
    {
       
        ICollection<Category> GetByName(string name);

     
    }
}
