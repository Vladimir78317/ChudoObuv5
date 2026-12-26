using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv5;

partial class CartForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView grid;
    private DataGridViewTextBoxColumn gridColСумма;
    private DataGridViewTextBoxColumn gridColЦена;
    private DataGridViewTextBoxColumn gridColКоличество;
    private DataGridViewTextBoxColumn gridColРазмер;
    private DataGridViewTextBoxColumn gridColТовар;
    private Label total;
    private ComboBox customer;
    private Button confirm;
    private Button cancel;
    private Button back;
    private Button remove;
    private Button minus;
    private Button plus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartForm));
        grid = new DataGridView();
        total = new Label();
        customer = new ComboBox();
        confirm = new Button();
        cancel = new Button();
        back = new Button();
        remove = new Button();
        minus = new Button();
        plus = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = SystemColors.Window;
        grid.Location = new Point(15, 15);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.AutoGenerateColumns = false;
        gridColТовар = new DataGridViewTextBoxColumn();
        gridColТовар.Name = "Товар";
        gridColТовар.DataPropertyName = "Товар";
        gridColТовар.HeaderText = "Товар";
        gridColТовар.FillWeight = 220;
        gridColРазмер = new DataGridViewTextBoxColumn();
        gridColРазмер.Name = "Размер";
        gridColРазмер.DataPropertyName = "Размер";
        gridColРазмер.HeaderText = "Размер";
        gridColРазмер.FillWeight = 50;
        gridColРазмер.DefaultCellStyle.Format = "0.#";
        gridColКоличество = new DataGridViewTextBoxColumn();
        gridColКоличество.Name = "Количество";
        gridColКоличество.DataPropertyName = "Количество";
        gridColКоличество.HeaderText = "Количество";
        gridColКоличество.FillWeight = 68;
        gridColЦена = new DataGridViewTextBoxColumn();
        gridColЦена.Name = "Цена";
        gridColЦена.DataPropertyName = "Цена";
        gridColЦена.HeaderText = "Цена";
        gridColЦена.FillWeight = 80;
        gridColЦена.DefaultCellStyle.Format = "N2";
        gridColСумма = new DataGridViewTextBoxColumn();
        gridColСумма.Name = "Сумма";
        gridColСумма.DataPropertyName = "Сумма";
        gridColСумма.HeaderText = "Сумма";
        gridColСумма.FillWeight = 90;
        gridColСумма.DefaultCellStyle.Format = "N2";
        grid.Columns.AddRange(gridColТовар, gridColРазмер, gridColКоличество, gridColЦена, gridColСумма);
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(730, 330);
        grid.TabIndex = 0;
        // 
        // total
        // 
        total.Font = new Font("Calibri", 14F, FontStyle.Bold);
        total.Location = new Point(15, 403);
        total.Name = "total";
        total.Size = new Size(400, 30);
        total.TabIndex = 1;
        total.Text = "Итого: 0,00 ₽";
        //
        // customer — виден только менеджеру при создании заказа
        //
        customer.DropDownStyle = ComboBoxStyle.DropDownList;
        customer.Location = new Point(415, 403);
        customer.Name = "customer";
        customer.DisplayMember = "Name";
        customer.ValueMember = "Id";
        customer.Size = new Size(330, 30);
        customer.TabIndex = 5;
        customer.Visible = false;
        // 
        // confirm
        // 
        confirm.BackColor = Color.FromArgb(112, 178, 175);
        confirm.Location = new Point(15, 445);
        confirm.Name = "confirm";
        confirm.Click += ConfirmClick;
        confirm.Size = new Size(190, 40);
        confirm.TabIndex = 2;
        confirm.Text = "Подтвердить заказ";
        confirm.UseVisualStyleBackColor = false;
        // 
        // cancel
        // 
        cancel.BackColor = Color.FromArgb(210, 246, 231);
        cancel.Location = new Point(215, 445);
        cancel.Name = "cancel";
        cancel.Click += CancelClick;
        cancel.Size = new Size(190, 40);
        cancel.TabIndex = 3;
        cancel.Text = "Отказаться от заказа";
        cancel.UseVisualStyleBackColor = false;
        // 
        // back
        // 
        back.BackColor = Color.FromArgb(210, 246, 231);
        back.Location = new Point(645, 445);
        back.Name = "back";
        back.DialogResult = DialogResult.Cancel;
        back.Size = new Size(100, 40);
        back.TabIndex = 4;
        back.Text = "Назад";
        back.UseVisualStyleBackColor = false;
        plus.Name = "plus";
        plus.Text = "+1";
        plus.BackColor = Color.FromArgb(210, 246, 231);
        plus.Location = new Point(15, 355);
        plus.Size = new Size(65, 35);
        plus.UseVisualStyleBackColor = false;
        plus.Click += ChangeClick;
        minus.Name = "minus";
        minus.Text = "-1";
        minus.BackColor = Color.FromArgb(210, 246, 231);
        minus.Location = new Point(90, 355);
        minus.Size = new Size(65, 35);
        minus.UseVisualStyleBackColor = false;
        minus.Click += ChangeClick;
        remove.Name = "remove";
        remove.Text = "Удалить позицию";
        remove.BackColor = Color.FromArgb(210, 246, 231);
        remove.Location = new Point(165, 355);
        remove.Size = new Size(165, 35);
        remove.UseVisualStyleBackColor = false;
        remove.Click += ChangeClick;
        // 
        // CartForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(760, 500);
        Controls.Add(grid);
        Controls.Add(total);
        Controls.Add(customer);
        Controls.Add(confirm);
        Controls.Add(cancel);
        Controls.Add(back);
        Controls.Add(remove);
        Controls.Add(minus);
        Controls.Add(plus);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Icon = (Icon)resources.GetObject("$this.Icon");
        Name = "CartForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Оформление заказа";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }
}
