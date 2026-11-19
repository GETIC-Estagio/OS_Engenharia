using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de configuração utilizadas por setor.
    /// </summary>
    /// <typeparam name="SetorModel">Tipo utilizado por esta abstração.</typeparam>
    public class SetorConfiguration : IEntityTypeConfiguration<SetorModel>
    {
        /// <summary>
        /// Configura setor configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<SetorModel> builder)
        {
            builder.ToTable("os_tbSetor");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.Nome)
                .HasColumnName("sNome")
                .HasMaxLength(DefaultContext.MAX_LENGTH)
                .IsRequired();

            builder.Property(x => x.Telefone)
                .HasColumnName("sTelefone")
                .HasMaxLength(15)
                .IsRequired();

            builder.Property(x => x.Status).HasColumnName("iStatus").IsRequired().HasDefaultValue(1);
            builder.Property(x => x.DataCriacao).HasColumnName("dtDataCriacao").HasDefaultValue(DateTime.UtcNow);
            builder.Property(x => x.DataAtualizacao).HasColumnName("dtDataAtualizacao");
        }
    }
}
