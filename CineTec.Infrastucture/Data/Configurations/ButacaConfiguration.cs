using CineTec.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CineTec.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Configuración Fluent API para la entidad Butaca (tabla butacas).
    /// </summary>
    public class ButacaConfiguration : IEntityTypeConfiguration<Butaca>
    {
        public void Configure(EntityTypeBuilder<Butaca> entity)
        {
            entity.ToTable("butacas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SalaId).HasColumnName("sala_id");
            entity.Property(e => e.Fila).HasMaxLength(1);
            entity.Property(e => e.Codigo).HasMaxLength(10);

            entity.HasOne(d => d.Sala).WithMany(p => p.Butacas)
                .HasForeignKey(d => d.SalaId);
        }
    }
}
