using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de configuração utilizadas por avaliacao.
    /// </summary>
    /// <typeparam name="AvaliacaoModel">Tipo utilizado por esta abstração.</typeparam>
    public class AvaliacaoConfiguration : IEntityTypeConfiguration<AvaliacaoModel>
    {
        /// <summary>
        /// Configura avaliacao configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<AvaliacaoModel> builder)
        {
            builder.ToTable("os_tbAvaliacao");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.ChamadoId)
                .HasColumnName("iIdChamado")
                .IsRequired();

            builder.Property(x => x.Estrelas)
                .HasColumnName("iEstrelas")
                .IsRequired();

            builder.Property(x => x.Comentario)
                .HasColumnName("sComentario")
                .HasMaxLength(GlobalVariables.COMMENTARY);

            builder.HasOne(x => x.Chamado)
                .WithOne(x => x.Avaliacao)
                .HasForeignKey<AvaliacaoModel>(x => x.ChamadoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
