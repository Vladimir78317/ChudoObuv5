using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv5;

partial class CatalogForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel top;
    private PictureBox logo;
    private Label heading;
    private Label userName;
    private TextBox search;
    private ComboBox category;
    private ComboBox sort;
    private Button cart;
    private Button orders;
    private Button exit;
    private DataGridView list;
    private DataGridViewImageColumn picture;
    private DataGridViewTextBoxColumn description;
    private DataGridViewTextBoxColumn oldPrice;
    private DataGridViewTextBoxColumn cost;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CatalogForm));
        top = new Panel();
        logo = new PictureBox();
        heading = new Label();
        userName = new Label();
        search = new TextBox();
        category = new ComboBox();
        sort = new ComboBox();
        cart = new Button();
        orders = new Button();
        exit = new Button();
        list = new DataGridView();
        picture = new DataGridViewImageColumn();
        description = new DataGridViewTextBoxColumn();
        oldPrice = new DataGridViewTextBoxColumn();
        cost = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)list).BeginInit();
        top.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
        SuspendLayout();
        // 
        // top
        // 
        top.BackColor = Color.FromArgb(210, 246, 231);
        top.Controls.Add(logo);
        top.Controls.Add(heading);
        top.Controls.Add(userName);
        top.Controls.Add(search);
        top.Controls.Add(category);
        top.Controls.Add(sort);
        top.Controls.Add(cart);
        top.Controls.Add(orders);
        top.Controls.Add(exit);
        top.Dock = DockStyle.Top;
        top.Location = new Point(0, 0);
        top.Name = "top";
        top.Size = new Size(940, 150);
        top.TabIndex = 0;
        // 
        // logo
        // 
        logo.Image = (Image)resources.GetObject("logo.Image");
        logo.Location = new Point(12, 10);
        logo.Name = "logo";
        logo.Size = new Size(70, 80);
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        logo.TabIndex = 0;
        logo.TabStop = false;
        // 
        // heading
        // 
        heading.Font = new Font("Calibri", 14F, FontStyle.Bold);
        heading.Location = new Point(95, 18);
        heading.Name = "heading";
        heading.Size = new Size(480, 28);
        heading.TabIndex = 1;
        heading.Text = "Чудо Обувь — каталог";
        // 
        // userName
        // 
        userName.Font = new Font("Calibri", 10F);
        userName.Location = new Point(380, 48);
        userName.Name = "userName";
        userName.Size = new Size(430, 24);
        userName.TabIndex = 2;
        userName.Text = "Гость";
        userName.TextAlign = ContentAlignment.MiddleRight;
        // 
        // search
        // 
        search.Location = new Point(15, 105);
        search.Name = "search";
        search.TextChanged += FilterChanged;
        search.PlaceholderText = "Поиск...";
        search.Size = new Size(210, 27);
        search.TabIndex = 3;
        // 
        // category
        // 
        category.DropDownStyle = ComboBoxStyle.DropDownList;
        category.Location = new Point(235, 105);
        category.Name = "category";
        category.SelectedIndexChanged += FilterChanged;
        category.Size = new Size(190, 28);
        category.TabIndex = 4;
        // 
        // sort
        // 
        sort.DropDownStyle = ComboBoxStyle.DropDownList;
        sort.Location = new Point(435, 105);
        sort.Name = "sort";
        sort.SelectedIndexChanged += FilterChanged;
        sort.Size = new Size(235, 28);
        sort.TabIndex = 5;
        sort.Items.AddRange(new object[] { "Без сортировки", "Цена по возрастанию", "Цена по убыванию" });
        // 
        // cart
        // 
        cart.BackColor = Color.FromArgb(112, 178, 175);
        cart.Location = new Point(690, 98);
        cart.Name = "cart";
        cart.Click += CartClick;
        cart.Size = new Size(100, 40);
        cart.TabIndex = 6;
        cart.Text = "Заказ";
        cart.UseVisualStyleBackColor = false;
        // 
        // orders
        // 
        orders.BackColor = Color.FromArgb(112, 178, 175);
        orders.Location = new Point(800, 98);
        orders.Name = "orders";
        orders.Click += CartClick;
        orders.Size = new Size(100, 40);
        orders.TabIndex = 7;
        orders.Text = "Заказы";
        orders.UseVisualStyleBackColor = false;
        // 
        // exit
        // 
        exit.BackColor = Color.FromArgb(210, 246, 231);
        exit.Location = new Point(830, 15);
        exit.Name = "exit";
        exit.DialogResult = DialogResult.Cancel;
        exit.Size = new Size(90, 40);
        exit.TabIndex = 8;
        exit.Text = "Выйти";
        exit.UseVisualStyleBackColor = false;
        // 
        // list
        // 
        list.Dock = DockStyle.Fill;
        list.Location = new Point(0, 150);
        list.Name = "list";
        list.Size = new Size(940, 530);
        list.TabIndex = 1;
        list.ReadOnly = true;
        list.AllowUserToAddRows = false;
        list.AllowUserToDeleteRows = false;
        list.AllowUserToResizeRows = false;
        list.AllowUserToResizeColumns = false;
        list.AutoGenerateColumns = false;
        list.BackgroundColor = Color.White;
        list.BorderStyle = BorderStyle.None;
        list.RowHeadersVisible = false;
        list.ColumnHeadersVisible = false;
        list.MultiSelect = false;
        list.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        list.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        list.GridColor = Color.FromArgb(112, 178, 175);
        list.RowTemplate.Height = 154;
        list.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        list.DefaultCellStyle.Padding = new Padding(6);
        list.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 246, 231);
        list.DefaultCellStyle.SelectionForeColor = Color.Black;
        list.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        list.Cursor = Cursors.Hand;
        picture.Name = "picture";
        picture.HeaderText = "Фото";
        picture.Width = 150;
        picture.ImageLayout = DataGridViewImageCellLayout.Zoom;
        picture.DefaultCellStyle.NullValue = null;
        description.Name = "description";
        description.HeaderText = "Товар";
        description.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        description.SortMode = DataGridViewColumnSortMode.NotSortable;
        oldPrice.Name = "oldPrice";
        oldPrice.HeaderText = "Старая цена";
        oldPrice.Width = 132;
        oldPrice.DefaultCellStyle.Font = new Font("Calibri", 10F, FontStyle.Strikeout);
        oldPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        oldPrice.SortMode = DataGridViewColumnSortMode.NotSortable;
        cost.Name = "cost";
        cost.HeaderText = "Цена";
        cost.Width = 140;
        cost.DefaultCellStyle.Font = new Font("Calibri", 12F, FontStyle.Bold);
        cost.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        cost.SortMode = DataGridViewColumnSortMode.NotSortable;
        list.Columns.AddRange(picture, description, oldPrice, cost);
        list.CellClick += Pick;
        // 
        // CatalogForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(940, 680);
        Controls.Add(list);
        Controls.Add(top);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Icon = (Icon)resources.GetObject("$this.Icon");
        Name = "CatalogForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Каталог товаров";
        top.ResumeLayout(false);
        top.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)logo).EndInit();
        ((System.ComponentModel.ISupportInitialize)list).EndInit();
        ResumeLayout(false);
    }
}
