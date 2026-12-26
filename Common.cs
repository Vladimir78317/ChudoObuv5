using System.Drawing;
using System.IO;
using ChudoObuv5.Models;
namespace ChudoObuv5;
static class User {
    public static int Id;
    public static string Name = "Гость", Role = "Гость";
    public static bool IsManager => Role == "Менеджер" || IsAdmin;
    public static bool IsAdmin => Role == "Администратор";
    public static string Fio(Models.User? u) =>
        $"{u?.Фамилия} {u?.Имя} {u?.Отчество}";
}
static class Db {
    public static StoreDb Open() => new(new DbContextOptionsBuilder<StoreDb>()
        .UseSqlServer(@"Server=.\SQLEXPRESS;Database=demo2026;" +
        "Trusted_Connection=True;TrustServerCertificate=True").Options);
}
static class Ui {
    static Dictionary<string, Image> images = new();
    public static Image Photo(string? name) {
        string root = Path.Combine(AppContext.BaseDirectory, "Images");
        string path = Path.Combine(root, Path.GetFileName(name ?? ""));
        if (!File.Exists(path)) path = Path.Combine(root, "picture.png");
        if (!images.ContainsKey(path))
            images[path] = File.Exists(path)
                ? Image.FromFile(path) : new Bitmap(100, 100);
        return images[path];
    }
    public static DialogResult Show(Form form) {
        using (form) return form.ShowDialog();
    }
    public static string Money(decimal price) => price.ToString("N2") + " руб.";
    public static void Error(string s) => MessageBox.Show(s, "Ошибка",
        MessageBoxButtons.OK, MessageBoxIcon.Error);
    public static void Warn(string s) => MessageBox.Show(s, "Внимание",
        MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public static void Info(string s) => MessageBox.Show(s, "Информация",
        MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static bool Ask(string s) =>
        MessageBox.Show(s, "Подтверждение", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
}
