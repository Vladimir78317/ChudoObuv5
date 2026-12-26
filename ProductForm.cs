using ChudoObuv5.Models;
namespace ChudoObuv5;
public partial class ProductForm : Form {
    decimal price;
    List<StockItem> available = new();
    public ProductForm() => InitializeComponent();
    public ProductForm(Product p, decimal cost) : this() {
        price = cost;
        photo.Image = Ui.Photo(p.Изображение);
        valueManufacturer.Text = p.IdManufacturesNavigation?.Производство;
        valueTitle.Text = p.НаименованиеТовара;
        valueCategory.Text = p.IdCategoryNavigation?.Категория;
        valuePrice.Text = Ui.Money(price);
        valueComposition.Text = p.Состав ?? "";
        valueDescription.Text = p.Описание ?? "";
        using var db = Db.Open();
        var sizes = db.StockItems.Include(x => x.IdSizesNavigation)
            .Where(x => x.IdProducts == p.Id)
            .OrderBy(x => x.IdSizesNavigation!.Размер).ToList();
        valueSizes.Text = string.Join(", ",
            sizes.Select(x => x.IdSizesNavigation!.Размер));
        available = sizes.Where(x => x.Count > 0).ToList();
        size.DataSource = available
            .Select(x => x.IdSizesNavigation!.Размер).ToList();
        size.Enabled = count.Enabled = add.Enabled = User.Id != 0
            && available.Count > 0;
    }
    void AddClick(object sender, EventArgs e) {
        if (size.SelectedIndex < 0) return;
        var stock = available[size.SelectedIndex];
        int qty = (int)count.Value;
        var line = Cart.Items.FirstOrDefault(x => x.StockId == stock.Id);
        int total = qty + (line?.Количество ?? 0);
        if (total > stock.Count) {
            Ui.Warn("Недостаточно товара.");
            return;
        }
        if (line == null) {
            Cart.Items.Add(new CartLine {
                StockId = stock.Id,
                Товар = valueTitle.Text + " | " + valueManufacturer.Text,
                Размер = (decimal)stock.IdSizesNavigation!.Размер!,
                Количество = qty, Цена = price,
                Available = Convert.ToInt32(stock.Count)
            });
        }
        else line.Количество += qty;
        Ui.Info("Товар добавлен в корзину.");
    }
}
