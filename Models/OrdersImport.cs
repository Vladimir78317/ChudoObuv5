using System;
using System.Collections.Generic;

namespace ChudoObuv5.Models;

public partial class OrdersImport
{
    public int Id { get; set; }

    public DateOnly? ДатаЗаказа { get; set; }

    public int? IdUser { get; set; }

    public virtual User? IdUserNavigation { get; set; }

    public virtual ICollection<OrderStock> OrderStocks { get; set; } = new List<OrderStock>();
}
