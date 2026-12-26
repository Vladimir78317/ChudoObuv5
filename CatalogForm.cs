using System.Drawing;
namespace ChudoObuv5;
public partial class CatalogForm : Form {
    List<Models.Product> products = new();
    List<int?> sold = new();
    int? orderId; // null — каталог, 0 — новый заказ
    public CatalogForm() => InitializeComponent();
    public CatalogForm(bool pick, int id = 0) : this() {
        orderId = pick ? id : null;
        userName.Text = User.Name;
        search.Visible = category.Visible = sort.Visible = cart.Visible = User.Id != 0;
        orders.Visible = User.IsManager && !pick;
        using var db = Db.Open();
        category.DataSource = db.Categories.OrderBy(c => c.Категория).Select(c => c.Категория)
            .ToList().Prepend("Все категории").ToList();
        sort.SelectedIndex = 0;
        LoadProducts(); }
    void LoadProducts() {
        using var db = Db.Open();
        products = db.Products.Include(p => p.IdCategoryNavigation)
            .Include(p => p.IdManufacturesNavigation).Include(p => p.StockItems).ToList();
        var end = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 1); // начало месяца
        sold = db.OrderStocks.Where(x => x.IdOrderNavigation.ДатаЗаказа >= end.AddMonths(-1)
            && x.IdOrderNavigation.ДатаЗаказа < end)
            .Select(x => x.IdStockItemsNavigation.IdProducts).ToList();
        FilterChanged(); }
    decimal Price(Models.Product p) {
        decimal price = p.Цена ?? throw new Exception("Нет цены товара.");
        if (!sold.Contains(p.Id)) price *= 0.75m;
        return Math.Round(price, 2); }
    void FilterChanged(object? s = null, EventArgs? e = null) {
        var data = products.AsEnumerable();
        string text = search.Text.Trim().ToLower();
        if (category.SelectedIndex > 0)
            data = data.Where(p => p.IdCategoryNavigation?.Категория == category.Text);
        data = data.Where(p => (p.НаименованиеТовара + " " + p.Описание)
            .ToLower().Contains(text));
        if (sort.SelectedIndex == 1) data = data.OrderBy(Price);
        if (sort.SelectedIndex == 2) data = data.OrderByDescending(Price);
        list.Rows.Clear();
        foreach (var p in data) AddCard(p); }
    void AddCard(Models.Product p) {
        int count = p.StockItems.Sum(x => x.Count) ?? 0;
        decimal price = Price(p);
        string info = p.IdManufacturesNavigation?.Производство + " | " +
            p.НаименованиеТовара + "\n" + p.IdCategoryNavigation?.Категория +
            "\nКоличество: " + (count > 5 ? "много" : "мало") + "\n" + p.Состав;
        string old = price < p.Цена ? $"{p.Цена:N2} руб." : "";
        int i = list.Rows.Add(Ui.Photo(p.Изображение), info, old, Ui.Money(price));
        list.Rows[i].Tag = p;
        if (count <= 3) list.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 128, 128); }
    void Pick(object s, DataGridViewCellEventArgs e) {
        if (e.RowIndex < 0) return;
        var p = (Models.Product)list.Rows[e.RowIndex].Tag!;
        Ui.Show(new ProductForm(p, Price(p))); }
    void CartClick(object s, EventArgs e) {
        if (s == orders) Ui.Show(new OrdersForm());
        else if (Ui.Show(new CartForm(orderId ?? 0)) == DialogResult.OK && orderId != null) Close();
        if (Visible) LoadProducts(); }
}
