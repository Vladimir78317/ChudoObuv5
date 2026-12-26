using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ChudoObuv5.Models;

public partial class StoreDb : DbContext
{
    public StoreDb(DbContextOptions<StoreDb> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Manufacture> Manufactures { get; set; }

    public virtual DbSet<OrderStock> OrderStocks { get; set; }

    public virtual DbSet<OrdersImport> OrdersImports { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Size> Sizes { get; set; }

    public virtual DbSet<StockItem> StockItems { get; set; }

    public virtual DbSet<Subcategory> Subcategories { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Категория).HasMaxLength(255);
        });

        modelBuilder.Entity<Manufacture>(entity =>
        {
            entity.ToTable("Manufactures$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Производство).HasMaxLength(255);
        });

        modelBuilder.Entity<OrderStock>(entity =>
        {
            entity.HasKey(e => new { e.IdOrder, e.IdStockItems });

            entity.ToTable("Order_stock$");

            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.IdStockItems).HasColumnName("id_stock_items");
            entity.Property(e => e.ЦенаПродажи).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.OrderStocks)
                .HasForeignKey(d => d.IdOrder)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_stock$_Orders_import$");

            entity.HasOne(d => d.IdStockItemsNavigation).WithMany(p => p.OrderStocks)
                .HasForeignKey(d => d.IdStockItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_stock$_Stock_items$");
        });

        modelBuilder.Entity<OrdersImport>(entity =>
        {
            entity.ToTable("Orders_import$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.ДатаЗаказа).HasColumnName("Дата заказа");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.OrdersImports)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("FK_Orders_import$_Users$");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdCategory).HasColumnName("id_category");
            entity.Property(e => e.IdManufactures).HasColumnName("id_manufactures");
            entity.Property(e => e.IdSubcategory).HasColumnName("id_subcategory");
            entity.Property(e => e.Изображение).HasMaxLength(255);
            entity.Property(e => e.НаименованиеТовара)
                .HasMaxLength(255)
                .HasColumnName("Наименование товара");
            entity.Property(e => e.Описание).HasMaxLength(255);
            entity.Property(e => e.Состав).HasMaxLength(255);
            entity.Property(e => e.Цена).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdCategory)
                .HasConstraintName("FK_Products$_Categories$");

            entity.HasOne(d => d.IdManufacturesNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdManufactures)
                .HasConstraintName("FK_Products$_Manufactures$");

            entity.HasOne(d => d.IdSubcategoryNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.IdSubcategory)
                .HasConstraintName("FK_Products$_Subcategories$");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Roles$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Role1)
                .HasMaxLength(255)
                .HasColumnName("role");
        });

        modelBuilder.Entity<Size>(entity =>
        {
            entity.ToTable("Sizes$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Размер).HasColumnType("decimal(4, 1)");
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.ToTable("Stock_items$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.IdProducts).HasColumnName("id_products");
            entity.Property(e => e.IdSizes).HasColumnName("id_sizes");

            entity.HasOne(d => d.IdProductsNavigation).WithMany(p => p.StockItems)
                .HasForeignKey(d => d.IdProducts)
                .HasConstraintName("FK_Stock_items$_Products$");

            entity.HasOne(d => d.IdSizesNavigation).WithMany(p => p.StockItems)
                .HasForeignKey(d => d.IdSizes)
                .HasConstraintName("FK_Stock_items$_Sizes$");
        });

        modelBuilder.Entity<Subcategory>(entity =>
        {
            entity.ToTable("Subcategories$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Подкатегория).HasMaxLength(255);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users$");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.Имя).HasMaxLength(255);
            entity.Property(e => e.Логин).HasMaxLength(255);
            entity.Property(e => e.Отчество).HasMaxLength(255);
            entity.Property(e => e.Фамилия).HasMaxLength(255);

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .HasConstraintName("FK_Users$_Roles$");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
