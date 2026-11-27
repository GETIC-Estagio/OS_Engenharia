using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de configuração utilizadas por log.
    /// </summary>
    /// <typeparam name="LogModel">Tipo utilizado por esta abstração.</typeparam>
    public class LogConfiguration : IEntityTypeConfiguration<LogModel>
    {
        /// <summary>
        /// Configura log configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<LogModel> builder)
        {
            builder.ToTable("os_tbLog");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.Entidade)
                .HasColumnName("sEntidade")
                .HasMaxLength(GlobalVariables.ENTITY)
                .IsRequired();

            builder.Property(x => x.IdEntidade)
                .HasColumnName("iIdEntidade");

            builder.Property(x => x.Origem)
                .HasColumnName("sOrigem")
                .IsRequired();

            builder.Property(x => x.ValorAntigo)
                .HasColumnName("sValorAntigo")
                .IsRequired();

            builder.Property(x => x.ValorNovo)
                .HasColumnName("sValorNovo");
            
            builder.Property(x => x.DataCriacao).HasColumnName("dtDataCriacao");
        }
    }
}
