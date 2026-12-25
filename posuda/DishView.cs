using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace posuda
{
    public class DishView
    {
        public int DishId { get; set; }
        public string Article { get; set; } = null!;
        public string DishName { get; set; } = null!;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int ManufacturerId { get; set; }
        public int CategoryId { get; set; }


        public string CategoryName { get; set; } = null!;


        public string ManufacturerName { get; set; } = null!;

        public bool IsMatch { get; set; }
    }
}
