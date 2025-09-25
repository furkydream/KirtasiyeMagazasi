using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KirtasiyeMagazasi.Models;

namespace KirtasiyeMagazasi.Contracts
{
    public interface IproductRepo : IGenericRepo<Product>
    {
        
        ICollection<Product> GetProductName(string name);

    }
}
