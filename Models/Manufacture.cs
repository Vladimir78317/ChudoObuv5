using System;
using System.Collections.Generic;

namespace ChudoObuv5.Models;

public partial class Manufacture
{
    public int Id { get; set; }

    public string? Производство { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
