global using System;
global using System.Linq;
global using System.Collections.Generic;
global using System.Windows.Forms;
global using Microsoft.EntityFrameworkCore;
global using static System.Data.IsolationLevel;
using System.ComponentModel;
using App = System.Windows.Forms.Application;
namespace ChudoObuv5;
static class Program {
    [STAThread]
    static void Main() {
        ApplicationConfiguration.Initialize();
        App.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        App.ThreadException += (s, e) => Ui.Error(e.Exception.Message);
        App.Run(new LoginForm());
    }
}
class CartLine {
    public int StockId { get; set; }
    public string Товар { get; set; } = "";
    public decimal Размер { get; set; }
    public int Количество { get; set; }
    public decimal Цена { get; set; }
    public decimal Сумма => Количество * Цена;
    public int Available { get; set; }
}
static class Cart {
    public static BindingList<CartLine> Items = new();
    public static decimal Total => Items.Sum(x => x.Сумма);
}
