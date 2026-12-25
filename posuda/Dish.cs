using System;
using System.Collections.Generic;

namespace posuda;

public partial class Dish
{
    public int DishId { get; set; }

    public string Article { get; set; } = null!;

    public string DishName { get; set; } = null!;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;
}
