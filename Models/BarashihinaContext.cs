using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace demobar.Models;

public partial class BarashihinaContext : DbContext
{
    public BarashihinaContext()
    {
    }

    public BarashihinaContext(DbContextOptions<BarashihinaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderinfo> Orderinfos { get; set; }

    public virtual DbSet<Postavshik> Postavshiks { get; set; }

    public virtual DbSet<Proizvoditel> Proizvoditels { get; set; }

    public virtual DbSet<Pvz> Pvzs { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<Tovarname> Tovarnames { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=192.168.2.18;Port=5432;Database=barashihina;Username=barashihina;Password=34289");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("category_pkey");

            entity.ToTable("category", "demo");

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName).HasColumnName("category_name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("order_pkey");

            entity.ToTable("order", "demo");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.OrderCode).HasColumnName("order_code");
            entity.Property(e => e.OrderDate).HasColumnName("order_date");
            entity.Property(e => e.OrderDelivery).HasColumnName("order_delivery");
            entity.Property(e => e.OrderPvz).HasColumnName("order_pvz");
            entity.Property(e => e.OrderStatus).HasColumnName("order_status");
            entity.Property(e => e.OrderUser).HasColumnName("order_user");

            entity.HasOne(d => d.OrderPvzNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OrderPvz)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("order_order_pvz_fkey");

            entity.HasOne(d => d.OrderStatusNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OrderStatus)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("order_order_status_fkey");

            entity.HasOne(d => d.OrderUserNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OrderUser)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("order_order_user_fkey");
        });

        modelBuilder.Entity<Orderinfo>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("orderinfo", "demo");

            entity.Property(e => e.OrderinfoArticul).HasColumnName("orderinfo_articul");
            entity.Property(e => e.OrderinfoEd).HasColumnName("orderinfo_ed");
            entity.Property(e => e.OrderinfoOrder).HasColumnName("orderinfo_order");

            entity.HasOne(d => d.OrderinfoArticulNavigation).WithMany()
                .HasForeignKey(d => d.OrderinfoArticul)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("orderinfo_orderinfo_articul_fkey");

            entity.HasOne(d => d.OrderinfoOrderNavigation).WithMany()
                .HasForeignKey(d => d.OrderinfoOrder)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("orderinfo_orderinfo_order_fkey");
        });

        modelBuilder.Entity<Postavshik>(entity =>
        {
            entity.HasKey(e => e.PostavshikId).HasName("postavshik_pkey");

            entity.ToTable("postavshik", "demo");

            entity.Property(e => e.PostavshikId).HasColumnName("postavshik_id");
            entity.Property(e => e.PostavshikName).HasColumnName("postavshik_name");
        });

        modelBuilder.Entity<Proizvoditel>(entity =>
        {
            entity.HasKey(e => e.ProizvoditelId).HasName("proizvoditel_pkey");

            entity.ToTable("proizvoditel", "demo");

            entity.Property(e => e.ProizvoditelId).HasColumnName("proizvoditel_id");
            entity.Property(e => e.ProizvoditelName).HasColumnName("proizvoditel_name");
        });

        modelBuilder.Entity<Pvz>(entity =>
        {
            entity.HasKey(e => e.PvzId).HasName("pvz_pkey");

            entity.ToTable("pvz", "demo");

            entity.Property(e => e.PvzId).HasColumnName("pvz_id");
            entity.Property(e => e.PvzName).HasColumnName("pvz_name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("role_pkey");

            entity.ToTable("role", "demo");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("status_pkey");

            entity.ToTable("status", "demo");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.StatusName).HasColumnName("status_name");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.TovarArticul).HasName("tovar_pkey");

            entity.ToTable("tovar", "demo");

            entity.Property(e => e.TovarArticul).HasColumnName("tovar_articul");
            entity.Property(e => e.TovarCategory).HasColumnName("tovar_category");
            entity.Property(e => e.TovarCost).HasColumnName("tovar_cost");
            entity.Property(e => e.TovarDesc).HasColumnName("tovar_desc");
            entity.Property(e => e.TovarFoto).HasColumnName("tovar_foto");
            entity.Property(e => e.TovarKolvo).HasColumnName("tovar_kolvo");
            entity.Property(e => e.TovarPostavshik).HasColumnName("tovar_postavshik");
            entity.Property(e => e.TovarProizvoditel).HasColumnName("tovar_proizvoditel");
            entity.Property(e => e.TovarSale).HasColumnName("tovar_sale");
            entity.Property(e => e.TovarTovarname).HasColumnName("tovar_tovarname");

            entity.HasOne(d => d.TovarCategoryNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.TovarCategory)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovar_tovar_category_fkey");

            entity.HasOne(d => d.TovarPostavshikNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.TovarPostavshik)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovar_tovar_postavshik_fkey");

            entity.HasOne(d => d.TovarProizvoditelNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.TovarProizvoditel)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovar_tovar_proizvoditel_fkey");

            entity.HasOne(d => d.TovarTovarnameNavigation).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.TovarTovarname)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("tovar_tovar_tovarname_fkey");
        });

        modelBuilder.Entity<Tovarname>(entity =>
        {
            entity.HasKey(e => e.TovarnameId).HasName("tovarname_pkey");

            entity.ToTable("tovarname", "demo");

            entity.Property(e => e.TovarnameId).HasColumnName("tovarname_id");
            entity.Property(e => e.TovarnameName).HasColumnName("tovarname_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("user_pkey");

            entity.ToTable("user", "demo");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.UserFio).HasColumnName("user_fio");
            entity.Property(e => e.UserLogin).HasColumnName("user_login");
            entity.Property(e => e.UserPassword).HasColumnName("user_password");
            entity.Property(e => e.UserRole).HasColumnName("user_role");

            entity.HasOne(d => d.UserRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserRole)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("user_user_role_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
