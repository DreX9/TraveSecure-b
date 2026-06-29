using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelSecure.Core.Entities;

namespace TravelSecure.Infrastructure.Data
{
    /// <summary>
    /// Contexto de Entity Framework Core que gestiona la interacción con la base de datos SQL Server.
    /// Define las entidades, sus configuraciones, relaciones y restricciones.
    /// </summary>
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<UserEntity> UserEntity { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserEntity>()
           .HasIndex(u => u.Email)
           .IsUnique();

            modelBuilder.Entity<UserEntity>()
                .Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<UserEntity>()
                .Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<UserEntity>()
                .Property(u => u.Password)
                .IsRequired();

            modelBuilder.Entity<UserEntity>()
                .Property(u => u.Dni)
                .IsRequired()
                .HasMaxLength(8);

            modelBuilder.Entity<UserEntity>()
                .Property(u => u.TransportCompany)
                .HasMaxLength(200);

            modelBuilder.Entity<UserEntity>()
                .Property(u => u.RefreshToken)
                .HasMaxLength(500);
        }


    }
}
