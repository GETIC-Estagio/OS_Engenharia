using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de configuração utilizadas por prazo.
    /// </summary>
    /// <typeparam name="PrazoPadraoModel">Tipo utilizado por esta abstração.</typeparam>
    public class PrazoConfiguration : IEntityTypeConfiguration<PrazoPadraoModel>
    {
        /// <summary>
        /// Configura prazo configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<PrazoPadraoModel> builder)
        {
            builder.ToTable("os_tbPrazoPadrao");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.Nome)
                .HasColumnName("sNome")
                .HasMaxLength(GlobalVariables.NAME)
                .IsRequired();

            builder.Property(x => x.Dias)
                .HasColumnName("iDias")
                .IsRequired();

            builder.Property(x => x.GestorId)
                .HasColumnName("iIdGestor")
                .IsRequired();

            builder.HasOne(x => x.Usuario)
                .WithMany(x => x.Prazos)
                .HasForeignKey(x => x.GestorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
