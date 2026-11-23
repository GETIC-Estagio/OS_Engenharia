using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de configuração utilizadas por historico de chamado.
    /// </summary>
    /// <typeparam name="HistoricoChamadoModel">Tipo utilizado por esta abstração.</typeparam>
    public class HistoricoChamadoConfiguration : IEntityTypeConfiguration<HistoricoChamadoModel>
    {
        /// <summary>
        /// Configura historico chamado configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<HistoricoChamadoModel> builder)
        {
            builder.ToTable("os_tbHistoricoChamado");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.ChamadoId)
                .HasColumnName("iIdChamado")
                .IsRequired();

            builder.Property(x => x.StatusOSId)
                .HasColumnName("iIdStatusChamado")
                .IsRequired();

            builder.Property(x => x.ResponsavelId)
                .HasColumnName("iIdResponsavelStatus")
                .HasMaxLength(DefaultContext.MAX_LENGTH)
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnName("sDescricao")
                .HasDefaultValue(1000);

            builder.Property(x => x.DataCriacao).HasColumnName("dtDataCriacao");
            
            builder.HasOne(x => x.Chamado)
                .WithMany()
                .HasForeignKey(x => x.ChamadoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.StatusOS)
                .WithMany()
                .HasForeignKey(x => x.StatusOSId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Responsavel)
                .WithMany()
                .HasForeignKey(x => x.ResponsavelId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
