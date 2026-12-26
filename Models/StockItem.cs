using System;
using System.Collections.Generic;

namespace ChudoObuv5.Models;

public partial class StockItem
{
    public int Id { get; set; }

    public int? IdProducts { get; set; }

    public int? IdSizes { get; set; }

    public int? Count { get; set; }

    public virtual Product? IdProductsNavigation { get; set; }

    public virtual Size? IdSizesNavigation { get; set; }

    public virtual ICollection<OrderStock> OrderStocks { get; set; } = new List<OrderStock>();
}
