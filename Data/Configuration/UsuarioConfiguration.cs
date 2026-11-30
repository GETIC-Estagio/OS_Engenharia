using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de configuração utilizadas por usuario.
    /// </summary>
    /// <typeparam name="UsuarioModel">Tipo utilizado por esta abstração.</typeparam>
    public class UsuarioConfiguration : IEntityTypeConfiguration<UsuarioModel>
    {
        /// <summary>
        /// Configura usuario configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<UsuarioModel> builder)
        {
            builder.ToTable("os_tbUsuario");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.Nome)
                .HasColumnName("sNome")
                .HasMaxLength(GlobalVariables.NAME)
                .IsRequired();

            builder.Property(x => x.Email)
                .HasColumnName("sEmail")
                .HasMaxLength(GlobalVariables.EMAIL)
                .IsRequired();

            builder.Property(x => x.SenhaHash)
                .HasColumnName("sHashSenha")
                .HasMaxLength(GlobalVariables.PASSWORD)
                .IsRequired();

            builder.Property(x => x.Perfil)
                .HasColumnName("iPerfil")
                .HasDefaultValue(1)
                .IsRequired();

            builder.Property(x => x.SetorId)
                .HasColumnName("iIdSetor");

            builder.Property(x => x.Status).HasColumnName("iStatus").IsRequired().HasDefaultValue(1);
            builder.Property(x => x.DataCriacao).HasColumnName("dtDataCriacao");
            builder.Property(x => x.DataAtualizacao).HasColumnName("dtDataAtualizacao");

            builder.HasOne(x => x.Setor)
                .WithMany(x => x.Usuarios)
                .HasForeignKey(x => x.SetorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}