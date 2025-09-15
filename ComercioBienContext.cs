using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProduccionBackDe0.Models;

public partial class ComercioBienContext : DbContext
{
    public ComercioBienContext()
    {

    }

    public ComercioBienContext(DbContextOptions<ComercioBienContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Articulo> Articulos { get; set; }

    public virtual DbSet<DetallesFactura> DetallesFacturas { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<FormasPago> FormasPagos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=JERO\\SQLEXPRESSS;Database=Comercio_Bien;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Articulo>(entity =>
        {
            entity.HasKey(e => e.CodArticulo).HasName("pk_articulo");

            entity.Property(e => e.CodArticulo).HasColumnName("cod_articulo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.PreUnitario)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("pre_unitario");
        });

        modelBuilder.Entity<DetallesFactura>(entity =>
        {
            entity.HasKey(e => e.CodDetalleFactura).HasName("pk_detalleFactura");

            entity.Property(e => e.CodDetalleFactura)
                .ValueGeneratedNever()
                .HasColumnName("cod_detalleFactura");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.CodArticulo).HasColumnName("cod_articulo");
            entity.Property(e => e.NroFactura).HasColumnName("nro_factura");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.NroFactura).HasName("pk_factura");

            entity.Property(e => e.NroFactura).HasColumnName("nro_factura");
            entity.Property(e => e.Cliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("cliente");
            entity.Property(e => e.CodFormaPago).HasColumnName("cod_formaPago");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("fecha");

            entity.HasOne(d => d.CodFormaPagoNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.CodFormaPago)
                .HasConstraintName("fk_formaPago");
        });

        modelBuilder.Entity<FormasPago>(entity =>
        {
            entity.HasKey(e => e.CodFormaPago).HasName("pk_FormaPago");

            entity.ToTable("FormasPago");

            entity.Property(e => e.CodFormaPago).HasColumnName("cod_formaPago");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("descripcion");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
