using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AutoWebshopAPI.Models;

public partial class AutoShopContext : DbContext
{
    public AutoShopContext()
    {
    }

    public AutoShopContext(DbContextOptions<AutoShopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alkatresz> Alkatreszs { get; set; }

    public virtual DbSet<Kategoria> Kategoria { get; set; }

    public virtual DbSet<Rendeles> Rendeles { get; set; }

    public virtual DbSet<RendelesTetel> RendelesTetels { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:bence-autoshop-srv.database.windows.net,1433;Initial Catalog=AutoWebshopDb;Persist Security Info=False;User ID=benceadmin;Password=Password123;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alkatresz>(entity =>
        {
            entity.HasKey(e => e.AlkatreszId).HasName("PK__Alkatres__8A2016C1CC87431A");

            entity.ToTable("Alkatresz");

            entity.HasIndex(e => e.Cikkszam, "UQ__Alkatres__7ED9DC87885C8FC1").IsUnique();

            entity.Property(e => e.AlkatreszId).HasColumnName("AlkatreszID");
            entity.Property(e => e.Cikkszam).HasMaxLength(30);
            entity.Property(e => e.Gyarto).HasMaxLength(50);
            entity.Property(e => e.KategoriaFk).HasColumnName("KategoriaFK");
            entity.Property(e => e.Nev).HasMaxLength(100);
        });

        modelBuilder.Entity<Kategoria>(entity =>
        {
            entity.HasKey(e => e.KategoriaId).HasName("PK__Kategori__37D210EC226AB665");

            entity.HasIndex(e => e.Nev, "UQ__Kategori__C7D0355D76C33E57").IsUnique();

            entity.Property(e => e.KategoriaId).HasColumnName("KategoriaID");
            entity.Property(e => e.Nev).HasMaxLength(50);
        });

        modelBuilder.Entity<Rendeles>(entity =>
        {
            entity.HasKey(e => e.RendelesId).HasName("PK__Rendeles__8DBDC2AD36B2E209");

            entity.Property(e => e.RendelesId).HasColumnName("RendelesID");
            entity.Property(e => e.VasarloNev).HasMaxLength(100);
        });

        modelBuilder.Entity<RendelesTetel>(entity =>
        {
            entity.HasKey(e => e.TetelId).HasName("PK__Rendeles__18F19F747188C0FF");

            entity.ToTable("RendelesTetel");

            entity.Property(e => e.TetelId).HasColumnName("TetelID");
            entity.Property(e => e.AlkatreszFk).HasColumnName("AlkatreszFK");
            entity.Property(e => e.RendelesFk).HasColumnName("RendelesFK");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
