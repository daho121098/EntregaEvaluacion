using System.Collections.Generic;
using System.Net.Sockets;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using Servicios.API.Modelo;

namespace Servicios.API.Conexion
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        //public DbSet<Usuario> usuario { get; set; }
        public DbSet<Ticket> ticket { get; set; }
        public DbSet<Comentario> comentario { get; set; }
        public DbSet<Usuario> usuario { get; set; }
        public DbSet<Rol> rol { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Ticket)
                .WithMany(t => t.comentarios)
                .HasForeignKey(c => c.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.usuarios)
                .HasForeignKey(u => u.RolId);
        }

    }
}