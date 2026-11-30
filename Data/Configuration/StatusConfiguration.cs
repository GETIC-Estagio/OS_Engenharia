using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de status utilizadas por chamado.
    /// </summary>
    /// <typeparam name="StatusOSModel">Tipo utilizado por esta abstração.</typeparam>
    public class StatusConfiguration : IEntityTypeConfiguration<StatusOSModel>
    {
        /// <summary>
        /// Configura sttaus configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<StatusOSModel> builder)
        {
            builder.ToTable("os_tbStatusOS");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.Nome)
                .HasColumnName("sNome")
                .HasMaxLength(GlobalVariables.NAME)
                .IsRequired();

            builder.Property(x => x.PermiteConfirmacao)
                .HasColumnName("bPermiteConfirmacao")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.PermiteEncerramento)
                .HasColumnName("bPermiteEncerramento")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.PermiteCancelar)
                .HasColumnName("bPermiteCancelar")
                .HasDefaultValue(false)
                .IsRequired();
        }
    }
}
