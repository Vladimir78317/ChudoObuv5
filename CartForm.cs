using ChudoObuv5.Models;
namespace ChudoObuv5;
public partial class CartForm : Form {
    int orderId;
    public CartForm() => InitializeComponent();
    public CartForm(int id) : this() {
        orderId = id;
        grid.DataSource = Cart.Items;
        if (User.IsManager && id == 0) {
            customer.Visible = true;
            using var db = Db.Open();
            customer.DataSource = db.Users.AsEnumerable()
                .Select(x => new { x.Id, Name = User.Fio(x) }).ToList(); }
        RefreshTotal(); }
    void RefreshTotal() {
        grid.Refresh();
        total.Text = "Итого: " + Ui.Money(Cart.Total); }
    void ChangeClick(object sender, EventArgs e) {
        if (grid.CurrentRow?.DataBoundItem is not CartLine line) return;
        int qty = sender == remove ? 0 : line.Количество + (sender == plus ? 1 : -1);
        if (qty == 0 && !Ui.Ask("Удалить позицию?")) return;
        if (qty == 0) Cart.Items.Remove(line);
        else if (qty > line.Available) Ui.Warn("Недостаточно пар. Уменьшите количество.");
        else line.Количество = qty;
        RefreshTotal(); }
    void ConfirmClick(object sender, EventArgs e) {
        if (Cart.Items.Count == 0) Ui.Warn("Сначала добавьте товары.");
        else if (customer.Visible && customer.SelectedValue == null) Ui.Warn("Выберите клиента.");
        else if (Ui.Ask("Сохранить заказ?")) SaveOrder(); }
    void SaveOrder() {
        using var db = Db.Open();
        using var tr = db.Database.BeginTransaction(Serializable);
        int id = orderId;
        if (id == 0) {
            id = (db.OrdersImports.Max(x => (int?)x.Id) ?? 0) + 1;
            db.OrdersImports.Add(new OrdersImport { Id = id,
                IdUser = customer.Visible ? (int)customer.SelectedValue! : User.Id,
                ДатаЗаказа = DateOnly.FromDateTime(DateTime.Today) });
        } else if (db.OrdersImports.Find(id) == null) throw new Exception("Заказ удалён.");
        foreach (var item in Cart.Items) {
            var stock = db.StockItems.Find(item.StockId);
            if (item.Количество <= 0 || (stock?.Count ?? 0) < item.Количество)
                throw new Exception("Проверьте остаток: " + item.Товар);
            stock!.Count -= item.Количество;
            var line = db.OrderStocks.Find(id, stock.Id) ?? db.OrderStocks.Add(
                new OrderStock { IdOrder = id, IdStockItems = stock.Id }).Entity;
            int old = line.Количество ?? 0;
            decimal price = line.ЦенаПродажи ?? db.Products.Find(stock.IdProducts)!.Цена!.Value;
            line.Количество = old + item.Количество; // Цена ниже усредняется по парам
            line.ЦенаПродажи = Math.Round((price * old + item.Сумма) / line.Количество.Value, 4); }
        db.SaveChanges();
        tr.Commit();
        Cart.Items.Clear();
        Ui.Info("Заказ сохранён.");
        DialogResult = DialogResult.OK; }
    void CancelClick(object sender, EventArgs e) {
        if (!Ui.Ask("Отказаться от заказа?")) return;
        Cart.Items.Clear();
        Close(); }
}
