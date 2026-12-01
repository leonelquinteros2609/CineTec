using CineTec.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineTec.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Configuración Fluent API para la entidad Sala (tabla salas).
    /// </summary>
    public class SalaConfiguration : IEntityTypeConfiguration<Sala>
    {
        public void Configure(EntityTypeBuilder<Sala> entity)
        {
            entity.ToTable("salas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).HasMaxLength(50);
        }
    }
}
