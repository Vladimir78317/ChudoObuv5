namespace ChudoObuv5;
public partial class OrdersForm : Form {
    public OrdersForm() {
        InitializeComponent();
        date.Visible = save.Visible = remove.Visible = User.IsAdmin;
        date.MaxDate = DateTime.Today; }
    int Selected() => Convert.ToInt32(orders.CurrentRow?.Cells["Id"].Value);
    void OnShown(object? sender = null, EventArgs? e = null) {
        using var db = Db.Open();
        orders.DataSource = db.OrdersImports.Include(x => x.IdUserNavigation)
            .OrderByDescending(x => x.ДатаЗаказа).AsEnumerable().Select(x => new {
                x.Id, Дата = x.ДатаЗаказа?.ToDateTime(TimeOnly.MinValue),
                Клиент = User.Fio(x.IdUserNavigation) }).ToList();
        SelectOrder(); }
    void SelectOrder(object? sender = null, EventArgs? e = null) {
        using var db = Db.Open();
        int id = Selected();
        var rows = (from x in db.OrderStocks where x.IdOrder == id
                    let s = x.IdStockItemsNavigation
                    let p = s.IdProductsNavigation!
                    select new { s.Id, Товар = p.НаименованиеТовара,
                        Производство = p.IdManufacturesNavigation!.Производство,
                        Размер = s.IdSizesNavigation!.Размер, Количество = x.Количество ?? 0,
                        Цена = x.ЦенаПродажи ?? p.Цена!.Value }).ToList();
        items.DataSource = rows;
        total.Text = "Итого: " + Ui.Money(rows.Sum(x => x.Цена * x.Количество));
        var day = orders.CurrentRow?.Cells["Дата"].Value as DateTime? ?? DateTime.Today;
        date.Value = day < date.MinDate || day > date.MaxDate ? date.MaxDate : day; }
    void AddClick(object sender, EventArgs e) {
        int id = sender == add ? 0 : Selected();
        if (sender != add && id == 0) return;
        if (Cart.Items.Count > 0 && !Ui.Ask("Очистить корзину?")) return;
        Cart.Items.Clear();
        Ui.Show(new CatalogForm(true, id));
        Cart.Items.Clear();
        OnShown(); }
    void SaveClick(object sender, EventArgs e) => Edit(sender);
    void DeleteClick(object sender, EventArgs e) => Edit(sender);
    void Edit(object sender) {
        int id = Selected();
        if (id == 0 || (sender != delete && !User.IsAdmin)) return;
        int stock = Convert.ToInt32(items.CurrentRow?.Cells["Id"].Value);
        if (sender == remove && (stock == 0 || !Ui.Ask("Удалить позицию?"))) return;
        bool whole = sender == delete;
        if (whole && !Ui.Ask("Удалить заказ?")) return;
        using var db = Db.Open();
        using var tr = db.Database.BeginTransaction(Serializable);
        var order = db.OrdersImports.Find(id) ?? throw new Exception("Заказ удалён.");
        if (sender == save) order.ДатаЗаказа = DateOnly.FromDateTime(date.Value);
        else {
            var lines = db.OrderStocks.Include(x => x.IdStockItemsNavigation)
                .Where(x => x.IdOrder == id && (whole || x.IdStockItems == stock));
            foreach (var line in lines.ToList()) {
                line.IdStockItemsNavigation.Count += line.Количество ?? 0;
                db.OrderStocks.Remove(line); }
            if (whole) db.OrdersImports.Remove(order); }
        db.SaveChanges();
        tr.Commit();
        OnShown(); }
}
