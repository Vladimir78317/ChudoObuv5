namespace ChudoObuv5;
public partial class LoginForm : Form {
    public LoginForm() => InitializeComponent();
    void btnEnter_Click(object sender, EventArgs e) {
        using var db = Db.Open();
        var user = db.Users.Include(x => x.IdRoleNavigation)
            .FirstOrDefault(x => x.Логин == txtLogin.Text.Trim());
        if (user == null) {
            Ui.Warn("Логин не найден.");
            return;
        }
        string role = user!.IdRoleNavigation?.Role1 ?? "Гость";
        OpenCatalog(user.Id, User.Fio(user), role);
    }
    void GuestClick(object s, EventArgs e) => OpenCatalog(0, "Гость", "Гость");
    void OpenCatalog(int id, string name, string role) {
        User.Id = id;
        User.Name = name;
        User.Role = role;
        var form = new CatalogForm(false);
        Hide();
        Ui.Show(form);
        Cart.Items.Clear();
        txtLogin.Clear();
        Show();
    }
}
