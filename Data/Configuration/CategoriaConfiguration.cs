using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de configuração utilizadas por categoria.
    /// </summary>
    /// <typeparam name="CategoriaModel">Tipo utilizado por esta abstração.</typeparam>
    public class CategoriaConfiguration : IEntityTypeConfiguration<CategoriaModel>
    {
        /// <summary>
        /// Configura categoria configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<CategoriaModel> builder)
        {
            builder.ToTable("os_tbCategoria");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.Nome)
                .HasColumnName("sNome")
                .HasMaxLength(GlobalVariables.NAME)
                .IsRequired();

            builder.Property(x => x.CategoriaPaiId)
                .HasColumnName("iIdPai");

            builder.Property(x => x.PermiteTerceiros)
                .HasColumnName("bPermiteTerceiros")
                .IsRequired();

            builder.Property(x => x.Status).HasColumnName("iStatus").IsRequired();
            builder.Property(x => x.DataCriacao).HasColumnName("dtDataCriacao");
            builder.Property(x => x.DataAtualizacao).HasColumnName("dtDataAtualizacao");

            builder.HasOne(x => x.CategoriaPai)
            .WithMany(x => x.Subcategorias)
            .HasForeignKey(x => x.CategoriaPaiId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
