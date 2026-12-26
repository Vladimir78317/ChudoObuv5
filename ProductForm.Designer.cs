using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv5;

partial class ProductForm
{
    private System.ComponentModel.IContainer components = null;
    private PictureBox photo;
    private Panel infoPanel;
    private Label labelManufacturer;
    private Label labelTitle;
    private Label labelCategory;
    private Label labelPrice;
    private Label labelComposition;
    private Label labelDescription;
    private Label labelSizes;
    private Label valueManufacturer;
    private Label valueTitle;
    private Label valueCategory;
    private Label valuePrice;
    private Label valueComposition;
    private Label valueDescription;
    private Label valueSizes;
    private Label lblSize;
    private ComboBox size;
    private Label lblCount;
    private NumericUpDown count;
    private Button add;
    private Button close;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductForm));
        photo = new PictureBox();
        infoPanel = new Panel();
        labelManufacturer = new Label();
        valueManufacturer = new Label();
        labelTitle = new Label();
        valueTitle = new Label();
        labelCategory = new Label();
        valueCategory = new Label();
        labelPrice = new Label();
        valuePrice = new Label();
        labelComposition = new Label();
        valueComposition = new Label();
        labelDescription = new Label();
        valueDescription = new Label();
        labelSizes = new Label();
        valueSizes = new Label();
        lblSize = new Label();
        size = new ComboBox();
        lblCount = new Label();
        count = new NumericUpDown();
        add = new Button();
        close = new Button();
        ((System.ComponentModel.ISupportInitialize)photo).BeginInit();
        SuspendLayout();
        // 
        // photo
        // 
        photo.Location = new Point(20, 20);
        photo.Name = "photo";
        photo.Size = new Size(240, 240);
        photo.SizeMode = PictureBoxSizeMode.Zoom;
        photo.TabIndex = 0;
        photo.TabStop = false;
        // 
        // infoPanel
        // 
        infoPanel.AutoScroll = true;
        infoPanel.Location = new Point(280, 15);
        infoPanel.Name = "infoPanel";
        infoPanel.Size = new Size(570, 500);
        infoPanel.TabIndex = 1;
        // Поля описания товара: расположение и шрифты редактируются в Designer.
        labelManufacturer.Location = new Point(0, 0);
        labelManufacturer.Name = "labelManufacturer";
        labelManufacturer.Size = new Size(550, 18);
        labelManufacturer.Text = "Производство";
        valueManufacturer.Font = new Font("Calibri", 10F, FontStyle.Bold);
        valueManufacturer.Location = new Point(0, 19);
        valueManufacturer.Name = "valueManufacturer";
        valueManufacturer.Size = new Size(550, 42);
        infoPanel.Controls.Add(labelManufacturer);
        infoPanel.Controls.Add(valueManufacturer);
        labelTitle.Location = new Point(0, 65);
        labelTitle.Name = "labelTitle";
        labelTitle.Size = new Size(550, 18);
        labelTitle.Text = "Наименование";
        valueTitle.Font = new Font("Calibri", 10F, FontStyle.Bold);
        valueTitle.Location = new Point(0, 84);
        valueTitle.Name = "valueTitle";
        valueTitle.Size = new Size(550, 44);
        infoPanel.Controls.Add(labelTitle);
        infoPanel.Controls.Add(valueTitle);
        labelCategory.Location = new Point(0, 132);
        labelCategory.Name = "labelCategory";
        labelCategory.Size = new Size(550, 18);
        labelCategory.Text = "Категория";
        valueCategory.Font = new Font("Calibri", 10F, FontStyle.Bold);
        valueCategory.Location = new Point(0, 151);
        valueCategory.Name = "valueCategory";
        valueCategory.Size = new Size(550, 22);
        infoPanel.Controls.Add(labelCategory);
        infoPanel.Controls.Add(valueCategory);
        labelPrice.Location = new Point(0, 179);
        labelPrice.Name = "labelPrice";
        labelPrice.Size = new Size(550, 18);
        labelPrice.Text = "Цена";
        valuePrice.Font = new Font("Calibri", 10F, FontStyle.Bold);
        valuePrice.Location = new Point(0, 198);
        valuePrice.Name = "valuePrice";
        valuePrice.Size = new Size(550, 26);
        infoPanel.Controls.Add(labelPrice);
        infoPanel.Controls.Add(valuePrice);
        labelComposition.Location = new Point(0, 229);
        labelComposition.Name = "labelComposition";
        labelComposition.Size = new Size(550, 18);
        labelComposition.Text = "Состав";
        valueComposition.Font = new Font("Calibri", 10F, FontStyle.Bold);
        valueComposition.Location = new Point(0, 248);
        valueComposition.Name = "valueComposition";
        valueComposition.Size = new Size(550, 66);
        infoPanel.Controls.Add(labelComposition);
        infoPanel.Controls.Add(valueComposition);
        labelDescription.Location = new Point(0, 318);
        labelDescription.Name = "labelDescription";
        labelDescription.Size = new Size(550, 18);
        labelDescription.Text = "Описание";
        valueDescription.Font = new Font("Calibri", 10F, FontStyle.Bold);
        valueDescription.Location = new Point(0, 337);
        valueDescription.Name = "valueDescription";
        valueDescription.Size = new Size(550, 90);
        infoPanel.Controls.Add(labelDescription);
        infoPanel.Controls.Add(valueDescription);
        labelSizes.Location = new Point(0, 432);
        labelSizes.Name = "labelSizes";
        labelSizes.Size = new Size(550, 18);
        labelSizes.Text = "Размеры";
        valueSizes.Font = new Font("Calibri", 10F, FontStyle.Bold);
        valueSizes.Location = new Point(0, 451);
        valueSizes.Name = "valueSizes";
        valueSizes.Size = new Size(550, 44);
        infoPanel.Controls.Add(labelSizes);
        infoPanel.Controls.Add(valueSizes);
        // 
        // lblSize
        // 
        lblSize.Location = new Point(20, 545);
        lblSize.Name = "lblSize";
        lblSize.Size = new Size(80, 24);
        lblSize.TabIndex = 2;
        lblSize.Text = "Размер:";
        // 
        // size
        // 
        size.DropDownStyle = ComboBoxStyle.DropDownList;
        size.Location = new Point(105, 542);
        size.Name = "size";
        size.Size = new Size(120, 26);
        size.TabIndex = 3;
        // 
        // lblCount
        // 
        lblCount.Location = new Point(240, 545);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(90, 24);
        lblCount.TabIndex = 4;
        lblCount.Text = "Количество:";
        // 
        // count
        // 
        count.Location = new Point(330, 542);
        count.Minimum = 1;
        count.Maximum = 100000;
        count.Name = "count";
        count.Size = new Size(70, 26);
        count.TabIndex = 5;
        count.Value = 1;
        // 
        // add
        // 
        add.BackColor = Color.FromArgb(112, 178, 175);
        add.Location = new Point(20, 585);
        add.Name = "add";
        add.Click += AddClick;
        add.Size = new Size(200, 40);
        add.TabIndex = 6;
        add.Text = "Добавить в заказ";
        add.UseVisualStyleBackColor = false;
        // 
        // close
        // 
        close.BackColor = Color.FromArgb(210, 246, 231);
        close.Location = new Point(600, 585);
        close.Name = "close";
        close.DialogResult = DialogResult.Cancel;
        close.Size = new Size(140, 40);
        close.TabIndex = 7;
        close.Text = "Закрыть";
        close.UseVisualStyleBackColor = false;
        // 
        // ProductForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(870, 635);
        Controls.Add(photo);
        Controls.Add(infoPanel);
        Controls.Add(lblSize);
        Controls.Add(size);
        Controls.Add(lblCount);
        Controls.Add(count);
        Controls.Add(add);
        Controls.Add(close);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Icon = (Icon)resources.GetObject("$this.Icon");
        Name = "ProductForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Карточка товара";
        ((System.ComponentModel.ISupportInitialize)photo).EndInit();
        ResumeLayout(false);
    }
}
