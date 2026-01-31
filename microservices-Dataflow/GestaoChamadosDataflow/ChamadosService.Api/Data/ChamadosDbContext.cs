using ChamadosService.Api.Domain;
using ChamadosService.Api.Domain.Ref;
using Microsoft.EntityFrameworkCore;

namespace ChamadosService.Api.Data
{
    public class ChamadosDbContext : DbContext
    {
        public ChamadosDbContext(DbContextOptions<ChamadosDbContext> options) : base(options) { }

        public DbSet<Chamado> Chamados => Set<Chamado>();
        public DbSet<ItemChamado> ItensChamado => Set<ItemChamado>();
        public DbSet<Sistema> Sistemas => Set<Sistema>();
        public DbSet<Servico> Servicos => Set<Servico>();
        public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
        public DbSet<Equipamento> Equipamentos => Set<Equipamento>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Chamado>(e =>
            {
                e.ToTable("Chamado", "dbo");
                e.HasKey(x => x.ChamadoId);
                e.Property(x => x.ChamadoId).UseIdentityColumn();
                e.Property(x => x.Descricao).HasMaxLength(500);
                e.Property(x => x.DataAbertura).HasDefaultValueSql("GETUTCDATE()");
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<ItemChamado>(e =>
            {
                e.ToTable("ItemChamado", "dbo");
                e.HasKey(x => x.ItemChamadoId);
                e.Property(x => x.ItemChamadoId).UseIdentityColumn();
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");
                e.HasOne(x => x.Chamado)
                    .WithMany(c => c.Itens)
                    .HasForeignKey(x => x.ChamadoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Equipamento>(e =>
            {
                e.ToTable("Equipamento", "dbo");
                e.HasKey(x => x.EquipamentoId);
                e.Property(x => x.EquipamentoId).UseIdentityColumn();
                e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Fornecedor>(e =>
            {
                e.ToTable("Fornecedor", "dbo");
                e.HasKey(x => x.FornecedorId);
                e.Property(x => x.FornecedorId).UseIdentityColumn();
                e.Property(x => x.RazaoSocial).HasMaxLength(160).IsRequired();
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Sistema>(e =>
            {
                e.ToTable("Sistema", "dbo");
                e.HasKey(x => x.SistemaId);
                e.Property(x => x.SistemaId).UseIdentityColumn();
                e.Property(x => x.Nome).HasMaxLength(80).IsRequired();
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Servico>(e =>
            {
                e.ToTable("Servico", "dbo");
                e.HasKey(x => x.ServicoId);
                e.Property(x => x.ServicoId).UseIdentityColumn();
                e.Property(x => x.Nome).HasMaxLength(80).IsRequired();
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
