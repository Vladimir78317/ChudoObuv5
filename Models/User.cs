using System;
using System.Collections.Generic;

namespace ChudoObuv5.Models;

public partial class User
{
    public int Id { get; set; }

    public string? Фамилия { get; set; }

    public string? Имя { get; set; }

    public string? Отчество { get; set; }

    public string? Логин { get; set; }

    public int? IdRole { get; set; }

    public virtual Role? IdRoleNavigation { get; set; }

    public virtual ICollection<OrdersImport> OrdersImports { get; set; } = new List<OrdersImport>();
}
