using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Data.Configuration
{
    /// <summary>
    /// Reúne as opções de chamado utilizadas por chamado.
    /// </summary>
    /// <typeparam name="ChamadoModel">Tipo utilizado por esta abstração.</typeparam>
    public class ChamadoConfiguration : IEntityTypeConfiguration<ChamadoModel>
    {
        /// <summary>
        /// Configura chamado configuration no componente de infraestrutura correspondente.
        /// </summary>
        /// <param name="builder">Instância de <see cref="EntityTypeBuilderDocumento"/> utilizada pela operação.</param>
        /// <returns>Não possui valor de retorno.</returns>
        public void Configure(EntityTypeBuilder<ChamadoModel> builder)
        {
            builder.ToTable("os_tbChamado");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("iId");

            builder.Property(x => x.CategoriaId)
                .HasColumnName("iIdCategoria")
                .IsRequired();

            builder.Property(x => x.Descricao)
                .HasColumnName("sDescricao")
                .HasMaxLength(GlobalVariables.DESCRIPTION)
                .IsRequired();

            builder.Property(x => x.StatusOSId)
                .HasColumnName("iIdStatusChamado")
                .IsRequired();

            builder.Property(x => x.Prazo)
                .HasColumnName("dtPrazo");

            builder.Property(x => x.SolicitanteId)
                .HasColumnName("iIdSolicitante")
                .IsRequired();

            builder.Property(x => x.TecnicoId)
                .HasColumnName("iIdTecnico");

            builder.Property(x => x.GestorId)
                .HasColumnName("iIdGestor");

            builder.Property(x => x.Andar)
                .HasColumnName("iAndar")
                .IsRequired();

            builder.Property(x => x.Sala)
                .HasColumnName("sSala")
                .HasMaxLength(GlobalVariables.ROOM)
                .IsRequired();

            builder.Property(x => x.Protocolo)
                .HasColumnName("sProtocolo")
                .HasMaxLength(GlobalVariables.PROTOCOL)
                .IsRequired();

            builder.Property(x => x.Prioridade)
                .HasColumnName("iPrioridade");

            builder.Property(x => x.DataConclusao)
                .HasColumnName("dtDataConclusao");

            builder.Property(x => x.Confirmado)
                .HasColumnName("bConfirmado")
                .IsRequired();

            builder.Property(x => x.Status).HasColumnName("iStatus").IsRequired().HasDefaultValue(1);
            builder.Property(x => x.DataCriacao).HasColumnName("dtDataCriacao").HasDefaultValue();
            builder.Property(x => x.DataAtualizacao).HasColumnName("dtDataAtualizacao");

            builder.HasOne(x => x.Solicitante)
                .WithMany(x => x.ChamadosComoSolicitante)
                .HasForeignKey(x => x.SolicitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Tecnico)
                .WithMany(x => x.ChamadosComoTecnico)
                .HasForeignKey(x => x.TecnicoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Gestor)
                .WithMany(x => x.ChamadosComoGestor)
                .HasForeignKey(x => x.GestorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Categoria)
                .WithMany(x => x.Chamados)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.StatusOS)
                .WithMany(x => x.Chamados)
                .HasForeignKey(x => x.StatusOSId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
