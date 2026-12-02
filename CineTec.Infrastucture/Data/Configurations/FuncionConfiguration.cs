using CineTec.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineTec.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Configuración Fluent API para la entidad Funcion (tabla funciones).
    /// </summary>
    public class FuncionConfiguration : IEntityTypeConfiguration<Funcion>
    {
        public void Configure(EntityTypeBuilder<Funcion> entity)
        {
            entity.ToTable("funciones");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PeliculaId).HasColumnName("pelicula_id");
            entity.Property(e => e.SalaId).HasColumnName("sala_id");
            entity.Property(e => e.FechaHoraInicio).HasColumnName("fecha_hora_inicio");
            entity.Property(e => e.FechaHoraFin).HasColumnName("fecha_hora_fin");
            entity.Property(e => e.PrecioBase).HasColumnName("precio_base").HasPrecision(10, 2);
            entity.Property(e => e.Estado).HasMaxLength(20).HasDefaultValue("Activa");

            entity.HasOne(d => d.Pelicula).WithMany(p => p.Funciones)
                .HasForeignKey(d => d.PeliculaId);

            entity.HasOne(d => d.Sala).WithMany(p => p.Funciones)
                .HasForeignKey(d => d.SalaId);
        }
    }
}
