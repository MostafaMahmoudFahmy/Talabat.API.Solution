using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PictureUrl { get; set; }
        public int CategoryId { get; set; } // foregin key ==> ProductCategory
        public ProductCategory Category { get; set; }// Navigation Property One

        public int BrandId { get; set; }  // foregin key ==> ProductBrand
        public ProductBrand Brand { get; set; } // Navigation Property One


    }
}
