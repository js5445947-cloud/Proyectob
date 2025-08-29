using Application.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class BdContext : DbContext, IAppDbContext
    {
        public BdContext(DbContextOptions<BdContext> options) : base(options) { }

        // === DbSets ===
        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Proveedor> Proveedores => Set<Proveedor>();
        public DbSet<Venta> Ventas => Set<Venta>();
        public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
        public DbSet<Compra> Compras => Set<Compra>();
        public DbSet<DetalleCompra> DetallesCompra => Set<DetalleCompra>();
        public DbSet<Promocion> Promociones => Set<Promocion>();
        public DbSet<Devolucion> Devoluciones => Set<Devolucion>();
        public DbSet<AlertaStock> AlertasStock => Set<AlertaStock>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PRODUCTO
            modelBuilder.Entity<Producto>(e =>
            {
                e.Property(p => p.Nombre).HasMaxLength(200).IsRequired();
                e.Property(p => p.Categoria).HasMaxLength(100).IsRequired();
                e.Property(p => p.Precio).HasColumnType("decimal(18,2)");
            });

            // CLIENTE
            modelBuilder.Entity<Cliente>(e =>
            {
                e.Property(p => p.Nombre).HasMaxLength(200).IsRequired();
                e.Property(p => p.Documento).HasMaxLength(50).IsRequired();
                e.HasIndex(p => p.Documento).IsUnique();
            });

            // PROVEEDOR
            modelBuilder.Entity<Proveedor>(e =>
            {
                e.Property(p => p.Nombre).HasMaxLength(200).IsRequired();
                e.Property(p => p.Documento).HasMaxLength(50).IsRequired();
                e.HasIndex(p => p.Documento).IsUnique();
            });

            // VENTA
            modelBuilder.Entity<Venta>(e =>
            {
                e.Property(p => p.Total).HasColumnType("decimal(18,2)");
                e.HasOne(v => v.Cliente)
                 .WithMany(c => c.Ventas)
                 .HasForeignKey(v => v.ClienteId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // DETALLE VENTA
            modelBuilder.Entity<DetalleVenta>(e =>
            {
                e.Property(p => p.PrecioUnitario).HasColumnType("decimal(18,2)");
                e.HasOne(d => d.Venta)
                 .WithMany(v => v.Detalles)
                 .HasForeignKey(d => d.VentaId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(d => d.Producto)
                 .WithMany(p => p.DetallesVenta)
                 .HasForeignKey(d => d.ProductoId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // COMPRA
            modelBuilder.Entity<Compra>(e =>
            {
                e.Property(p => p.Total).HasColumnType("decimal(18,2)");
                e.HasOne(c => c.Proveedor)
                 .WithMany(p => p.Compras)
                 .HasForeignKey(c => c.ProveedorId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // DETALLE COMPRA
            modelBuilder.Entity<DetalleCompra>(e =>
            {
                e.Property(p => p.PrecioUnitario).HasColumnType("decimal(18,2)");
                e.HasOne(d => d.Compra)
                 .WithMany(c => c.Detalles)
                 .HasForeignKey(d => d.CompraId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(d => d.Producto)
                 .WithMany(p => p.DetallesCompra)
                 .HasForeignKey(d => d.ProductoId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // PROMOCION
            modelBuilder.Entity<Promocion>(e =>
            {
                e.Property(p => p.Nombre).HasMaxLength(200).IsRequired();
                e.Property(p => p.Descuento).HasColumnType("decimal(5,4)"); // 0.1500 = 15%
                e.HasOne(p => p.Producto)
                 .WithMany()
                 .HasForeignKey(p => p.ProductoId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // DEVOLUCION
            modelBuilder.Entity<Devolucion>(e =>
            {
                e.Property(p => p.Motivo).HasMaxLength(500).IsRequired();
                e.HasOne(d => d.Venta)
                 .WithMany()
                 .HasForeignKey(d => d.VentaId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(d => d.Producto)
                 .WithMany()
                 .HasForeignKey(d => d.ProductoId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ALERTA STOCK
            modelBuilder.Entity<AlertaStock>(e =>
            {
                e.Property(p => p.Mensaje).HasMaxLength(300).IsRequired();
                e.HasOne(a => a.Producto)
                 .WithMany()
                 .HasForeignKey(a => a.ProductoId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}