using System;
using System.Collections.Generic;

namespace ChudoObuv5.Models;

public partial class Size
{
    public int Id { get; set; }

    public decimal? Размер { get; set; }

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
