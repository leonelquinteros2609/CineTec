using CineTec.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineTec.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Configuración Fluent API para la entidad Usuario (tabla usuarios).
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> entity)
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
            entity.ToTable("usuarios");
            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Correo).HasColumnName("email").HasMaxLength(255).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Rol).HasMaxLength(20).HasDefaultValue("Cliente");
            entity.Property(e => e.FechaCreacion).HasColumnName("fecha_creacion");
        }
    }
}
