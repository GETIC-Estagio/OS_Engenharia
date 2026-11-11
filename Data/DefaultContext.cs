using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Models;
using System.Security.Cryptography.X509Certificates;

namespace OS_Engenharia.Data
{
    public class DefaultContext : DbContext
    {
        public DefaultContext(DbContextOptions<DefaultContext> options) : base(options) { }

        public DbSet<SetorModel> Setores { get; set; } = null!;
        public DbSet<UsuarioModel> Usuarios { get; set; } = null!;
        public DbSet<StatusOSModel> Status { get; set; } = null!;
        public DbSet<PrazoPadraoModel> Prazos { get; set; } = null!;
        public DbSet<HistoricoChamadoModel> Historicos { get; set; } = null!;
        public DbSet<AreaModel> Areas { get; set; } = null!;
        public DbSet<CategoriaModel> Categorias { get; set; } = null!;
        public DbSet<ChamadoModel> Chamados { get; set; } = null!;
        public DbSet<AvaliacaoModel> Avaliacoes { get; set; } = null!;
        public DbSet<LogModel> Logs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SetorModel>().ToTable("os_tbSetor");
            modelBuilder.Entity<UsuarioModel>().ToTable("os_tbUsuario");
            modelBuilder.Entity<StatusOSModel>().ToTable("os_tbStatusOS");
            modelBuilder.Entity<PrazoPadraoModel>().ToTable("os_tbPrazoPadrao");
            modelBuilder.Entity<HistoricoChamadoModel>().ToTable("os_tbHistoricoChamado");
            modelBuilder.Entity<AreaModel>().ToTable("os_tbArea");
            modelBuilder.Entity<CategoriaModel>().ToTable("os_tbCategoria");
            modelBuilder.Entity<ChamadoModel>().ToTable("os_tbChamado");
            modelBuilder.Entity<AvaliacaoModel>().ToTable("os_tbAvaliacao");
            modelBuilder.Entity<LogModel>().ToTable("os_tbLog");

            //Usuarios(N) -> Setor(1)
            modelBuilder.Entity<UsuarioModel>()
                .HasOne<SetorModel>()
                .WithMany()
                .HasForeignKey(e => e.SetorId)
                .OnDelete(DeleteBehavior.Cascade);

            //PrazoPadrao(N) -> Usuario(1)
            modelBuilder.Entity<PrazoPadraoModel>()
                .HasOne<UsuarioModel>()
                .WithMany()
                .HasForeignKey(p => p.GestorId)
                .OnDelete(DeleteBehavior.Cascade);

            //Categoria(auto-relacionamento)
            modelBuilder.Entity<CategoriaModel>()
                .HasOne<CategoriaModel>()
                .WithMany()
                .HasForeignKey(c => c.CategoriaPaiId)
                .OnDelete(DeleteBehavior.Cascade);

            //Avaliacao(1) -> Chamado(1)
            modelBuilder.Entity<AvaliacaoModel>()
                .HasOne<ChamadoModel>()
                .WithOne()
                .HasForeignKey<AvaliacaoModel>(a => a.ChamadoId)
                .OnDelete(DeleteBehavior.Cascade);

            //Chamado
            modelBuilder.Entity<ChamadoModel>(e =>
            {
                e.HasOne<CategoriaModel>().WithMany().HasForeignKey(c => c.CategoriaId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne<AreaModel>().WithMany().HasForeignKey(c => c.AreaId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne<StatusOSModel>().WithMany().HasForeignKey(c => c.StatusOSId).OnDelete(DeleteBehavior.Cascade);

                // Três FKs para Usuario: solicitante, técnico e gestor
                e.HasOne<UsuarioModel>().WithMany().HasForeignKey(c => c.SolicitanteId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<UsuarioModel>().WithMany().HasForeignKey(c => c.TecnicoId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<UsuarioModel>().WithMany().HasForeignKey(c => c.GestorId).OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(c => c.Protocolo).IsUnique();
            });

            //HistoricoChamado
            modelBuilder.Entity<HistoricoChamadoModel>(e =>
            {
                e.HasOne<ChamadoModel>().WithOne().HasForeignKey<HistoricoChamadoModel>(h => h.ChamadoId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne<StatusOSModel>().WithOne().HasForeignKey<HistoricoChamadoModel>(h => h.StatusOSId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne<UsuarioModel>().WithOne().HasForeignKey<HistoricoChamadoModel>(h => h.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
