using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KirtasiyeMagazasi.Models
{
    public class Product : BaseEntity
    {
        
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public bool IsDeleted { get; set; } = false;

        public Category Category { get; set; }

    }
}
