using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Models.Entities;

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
        public DbSet<CategoriaModel> Categorias { get; set; } = null!;
        public DbSet<ChamadoModel> Chamados { get; set; } = null!;
        public DbSet<AvaliacaoModel> Avaliacoes { get; set; } = null!;
        public DbSet<LogModel> Logs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DefaultContext).Assembly);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder b)
        {
            b.Properties<DateTime>().HaveColumnType("timestamp without time zone");
            b.Properties<DateTime?>().HaveColumnType("timestamp without time zone");
        }
    }
}
