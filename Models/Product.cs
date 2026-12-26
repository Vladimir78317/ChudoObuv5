using System;
using System.Collections.Generic;

namespace ChudoObuv5.Models;

public partial class Product
{
    public int Id { get; set; }

    public int? IdCategory { get; set; }

    public int? IdSubcategory { get; set; }

    public string? Изображение { get; set; }

    public string? НаименованиеТовара { get; set; }

    public int? IdManufactures { get; set; }

    public string? Описание { get; set; }

    public string? Состав { get; set; }

    public decimal? Цена { get; set; }

    public virtual Category? IdCategoryNavigation { get; set; }

    public virtual Manufacture? IdManufacturesNavigation { get; set; }

    public virtual Subcategory? IdSubcategoryNavigation { get; set; }

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
