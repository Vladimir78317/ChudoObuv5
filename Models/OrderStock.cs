using System;
using System.Collections.Generic;

namespace ChudoObuv5.Models;

public partial class OrderStock
{
    public int IdOrder { get; set; }

    public int IdStockItems { get; set; }

    public int? Количество { get; set; }

    public decimal? ЦенаПродажи { get; set; }

    public virtual OrdersImport IdOrderNavigation { get; set; } = null!;

    public virtual StockItem IdStockItemsNavigation { get; set; } = null!;
}
