using CineTec.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineTec.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Configuración Fluent API para la entidad Pelicula (tabla peliculas).
    /// </summary>
    public class PeliculaConfiguration : IEntityTypeConfiguration<Pelicula>
    {
        public void Configure(EntityTypeBuilder<Pelicula> entity)
        {
            entity.ToTable("peliculas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Titulo).HasMaxLength(150).IsRequired();
            entity.Property(e => e.DuracionMinutos).HasColumnName("duracion_min");
            entity.Property(e => e.Clasificacion).HasMaxLength(10);
            entity.Property(e => e.Genero).HasMaxLength(50);
            entity.Property(e => e.Estado).HasMaxLength(20).HasDefaultValue("Activa");
        }
    }
}
