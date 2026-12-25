using System;
using System.Collections.Generic;

namespace posuda;

public partial class Manufacturer
{
    public int ManufacturerId { get; set; }

    public string ManufacturerName { get; set; } = null!;

    public string? Country { get; set; }

    public virtual ICollection<Dish> Dishes { get; set; } = new List<Dish>();
}
