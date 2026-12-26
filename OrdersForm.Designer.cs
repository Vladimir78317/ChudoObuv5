using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv5;

partial class OrdersForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView orders;
    private DataGridViewTextBoxColumn ordersColКлиент;
    private DataGridViewTextBoxColumn ordersColДата;
    private DataGridViewTextBoxColumn ordersColId;
    private DataGridView items;
    private DataGridViewTextBoxColumn itemsColЦена;
    private DataGridViewTextBoxColumn itemsColКоличество;
    private DataGridViewTextBoxColumn itemsColРазмер;
    private DataGridViewTextBoxColumn itemsColПроизводство;
    private DataGridViewTextBoxColumn itemsColТовар;
    private DataGridViewTextBoxColumn itemsColId;
    private DateTimePicker date;
    private Button add;
    private Button delete;
    private Button save;
    private Button remove;
    private Button back;
    private Button addPosition;
    private Label total;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrdersForm));
        orders = new DataGridView();
        items = new DataGridView();
        date = new DateTimePicker();
        add = new Button();
        delete = new Button();
        save = new Button();
        remove = new Button();
        back = new Button();
        addPosition = new Button();
        total = new Label();
        ((System.ComponentModel.ISupportInitialize)orders).BeginInit();
        ((System.ComponentModel.ISupportInitialize)items).BeginInit();
        SuspendLayout();
        // 
        // orders
        // 
        orders.AllowUserToAddRows = false;
        orders.AllowUserToDeleteRows = false;
        orders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        orders.BackgroundColor = SystemColors.Window;
        orders.ColumnHeadersHeight = 29;
        orders.Location = new Point(15, 15);
        orders.MultiSelect = false;
        orders.Name = "orders";
        orders.SelectionChanged += SelectOrder;
        orders.AutoGenerateColumns = false;
        ordersColId = new DataGridViewTextBoxColumn();
        ordersColId.Name = "Id";
        ordersColId.DataPropertyName = "Id";
        ordersColId.HeaderText = "№";
        ordersColId.FillWeight = 45;
        ordersColДата = new DataGridViewTextBoxColumn();
        ordersColДата.Name = "Дата";
        ordersColДата.DataPropertyName = "Дата";
        ordersColДата.HeaderText = "Дата";
        ordersColДата.FillWeight = 100;
        ordersColДата.DefaultCellStyle.Format = "dd.MM.yyyy";
        ordersColКлиент = new DataGridViewTextBoxColumn();
        ordersColКлиент.Name = "Клиент";
        ordersColКлиент.DataPropertyName = "Клиент";
        ordersColКлиент.HeaderText = "Клиент";
        ordersColКлиент.FillWeight = 270;
        orders.Columns.AddRange(ordersColId, ordersColДата, ordersColКлиент);
        orders.ReadOnly = true;
        orders.RowHeadersVisible = false;
        orders.RowHeadersWidth = 51;
        orders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        orders.Size = new Size(830, 200);
        orders.TabIndex = 0;
        // 
        // items
        // 
        items.AllowUserToAddRows = false;
        items.AllowUserToDeleteRows = false;
        items.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        items.BackgroundColor = SystemColors.Window;
        items.ColumnHeadersHeight = 29;
        items.Location = new Point(15, 225);
        items.MultiSelect = false;
        items.Name = "items";
        items.AutoGenerateColumns = false;
        itemsColId = new DataGridViewTextBoxColumn();
        itemsColId.Name = "Id";
        itemsColId.DataPropertyName = "Id";
        itemsColId.HeaderText = "Код";
        itemsColId.FillWeight = 20;
        itemsColId.Visible = false;
        itemsColТовар = new DataGridViewTextBoxColumn();
        itemsColТовар.Name = "Товар";
        itemsColТовар.DataPropertyName = "Товар";
        itemsColТовар.HeaderText = "Товар";
        itemsColТовар.FillWeight = 160;
        itemsColПроизводство = new DataGridViewTextBoxColumn();
        itemsColПроизводство.Name = "Производство";
        itemsColПроизводство.DataPropertyName = "Производство";
        itemsColПроизводство.HeaderText = "Производство";
        itemsColПроизводство.FillWeight = 118;
        itemsColРазмер = new DataGridViewTextBoxColumn();
        itemsColРазмер.Name = "Размер";
        itemsColРазмер.DataPropertyName = "Размер";
        itemsColРазмер.HeaderText = "Размер";
        itemsColРазмер.FillWeight = 48;
        itemsColРазмер.DefaultCellStyle.Format = "0.#";
        itemsColКоличество = new DataGridViewTextBoxColumn();
        itemsColКоличество.Name = "Количество";
        itemsColКоличество.DataPropertyName = "Количество";
        itemsColКоличество.HeaderText = "Количество";
        itemsColКоличество.FillWeight = 70;
        itemsColЦена = new DataGridViewTextBoxColumn();
        itemsColЦена.Name = "Цена";
        itemsColЦена.DataPropertyName = "Цена";
        itemsColЦена.HeaderText = "Цена, руб.";
        itemsColЦена.FillWeight = 80;
        itemsColЦена.DefaultCellStyle.Format = "0.00##";
        items.Columns.AddRange(itemsColId, itemsColТовар, itemsColПроизводство, itemsColРазмер, itemsColКоличество, itemsColЦена);
        items.ReadOnly = true;
        items.RowHeadersVisible = false;
        items.RowHeadersWidth = 51;
        items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        items.Size = new Size(830, 190);
        items.TabIndex = 1;
        // 
        // date
        // 
        date.Format = DateTimePickerFormat.Short;
        date.Location = new Point(340, 458);
        date.Name = "date";
        date.Size = new Size(120, 28);
        date.TabIndex = 2;
        // 
        // add
        // 
        add.BackColor = Color.FromArgb(112, 178, 175);
        add.Location = new Point(15, 454);
        add.Name = "add";
        add.Click += AddClick;
        add.Size = new Size(150, 38);
        add.TabIndex = 3;
        add.Text = "Добавить заказ";
        add.UseVisualStyleBackColor = false;
        // 
        // delete
        // 
        delete.BackColor = Color.FromArgb(210, 246, 231);
        delete.Location = new Point(175, 454);
        delete.Name = "delete";
        delete.Click += DeleteClick;
        delete.Size = new Size(150, 38);
        delete.TabIndex = 4;
        delete.Text = "Удалить заказ";
        delete.UseVisualStyleBackColor = false;
        // 
        // save
        // 
        save.BackColor = Color.FromArgb(112, 178, 175);
        save.Location = new Point(468, 454);
        save.Name = "save";
        save.Click += SaveClick;
        save.Size = new Size(120, 38);
        save.TabIndex = 5;
        save.Text = "Сохранить дату";
        save.UseVisualStyleBackColor = false;
        // 
        // remove
        // 
        remove.BackColor = Color.FromArgb(210, 246, 231);
        remove.Location = new Point(596, 454);
        remove.Name = "remove";
        remove.Click += DeleteClick;
        remove.Size = new Size(140, 38);
        remove.TabIndex = 6;
        remove.Text = "Удалить позицию";
        remove.UseVisualStyleBackColor = false;
        // 
        // back
        // 
        back.BackColor = Color.FromArgb(210, 246, 231);
        back.Location = new Point(745, 454);
        back.Name = "back";
        back.DialogResult = DialogResult.Cancel;
        back.Size = new Size(100, 38);
        back.TabIndex = 7;
        back.Text = "Назад";
        back.UseVisualStyleBackColor = false;
        //
        // addPosition
        //
        addPosition.BackColor = Color.FromArgb(112, 178, 175);
        addPosition.Location = new Point(15, 500);
        addPosition.Name = "addPosition";
        addPosition.Click += AddClick;
        addPosition.Size = new Size(180, 35);
        addPosition.TabIndex = 8;
        addPosition.Text = "Добавить позицию";
        addPosition.UseVisualStyleBackColor = false;
        // 
        // OrdersForm
        total.Location = new Point(15, 420);
        total.Size = new Size(420, 26);
        total.Name = "total";
        total.Font = new Font("Calibri", 12, FontStyle.Bold);
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(860, 550);
        Controls.Add(orders);
        Controls.Add(items);
        Controls.Add(date);
        Controls.Add(add);
        Controls.Add(delete);
        Controls.Add(save);
        Controls.Add(remove);
        Controls.Add(back);
        Controls.Add(addPosition);
        Controls.Add(total);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Icon = (Icon)resources.GetObject("$this.Icon");
        Name = "OrdersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Заказы";
        ((System.ComponentModel.ISupportInitialize)orders).EndInit();
        ((System.ComponentModel.ISupportInitialize)items).EndInit();
        Shown += OnShown;
        ResumeLayout(false);
    }
}
