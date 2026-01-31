using GestaoChamados.Domain;
using GestaoChamados.Domain.Ref;
using Microsoft.EntityFrameworkCore;

namespace GestaoChamados.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Chamado> Chamados => Set<Chamado>();
        public DbSet<ItemChamado> ItensChamado => Set<ItemChamado>();
        public DbSet<FaturamentoItemChamado> FaturamentosItemChamado => Set<FaturamentoItemChamado>();
        public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
        public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();
        public DbSet<Sistema> Sistemas => Set<Sistema>();
        public DbSet<Servico> Servicos => Set<Servico>();
        public DbSet<PrecoEquipamento> PrecosEquipamento => Set<PrecoEquipamento>();
        public DbSet<CoberturaContrato> CoberturasContrato => Set<CoberturaContrato>();
        public DbSet<BonusMulta> BonusMultas => Set<BonusMulta>();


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
                // DataFinalizacao é opcional (NULL), sem default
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

            // << novo: FaturamentoItemChamado
            modelBuilder.Entity<FaturamentoItemChamado>(e =>
            {
                e.ToTable("FaturamentoItemChamado", "dbo");
                e.HasKey(x => x.FaturamentoItemChamadoId);
                e.Property(x => x.FaturamentoItemChamadoId).UseIdentityColumn();

                // Precisões monetárias
                e.Property(x => x.PrecoUnitarioAplicado).HasColumnType("decimal(18,2)");
                e.Property(x => x.PercentualCobertura).HasColumnType("decimal(5,2)");
                e.Property(x => x.PercentualBonusMulta).HasColumnType("decimal(5,2)");
                e.Property(x => x.ValorTotal).HasColumnType("decimal(18,2)");

                e.Property(x => x.Moeda).HasMaxLength(3).IsRequired().HasDefaultValue("BRL");
                e.Property(x => x.EmitidaEm).HasDefaultValueSql("GETUTCDATE()");
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");

                // Regras de integridade
                e.HasCheckConstraint("CK_Fat_PrecoUnitario", "[PrecoUnitarioAplicado] >= 0");
                e.HasCheckConstraint("CK_Fat_ValorTotal", "[ValorTotal] >= 0");
                e.HasCheckConstraint("CK_Fat_Cobertura", "[PercentualCobertura] >= 0 AND [PercentualCobertura] <= 100");
                e.HasCheckConstraint("CK_Fat_Bonus", "[PercentualBonusMulta] >= -5 AND [PercentualBonusMulta] <= 5");
                e.HasCheckConstraint("CK_Fat_Moeda", "[Moeda] = 'BRL'");

                // 1:1 com ItemChamado (FK única)
                e.HasOne(x => x.ItemChamado)
                    .WithOne(i => i.Faturamento)
                    .HasForeignKey<FaturamentoItemChamado>(x => x.ItemChamadoId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => x.ItemChamadoId).IsUnique()
                 .HasDatabaseName("UX_FaturamentoItemChamado_Item");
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

            // PrecoEquipamento
            modelBuilder.Entity<PrecoEquipamento>(e =>
            {
                e.ToTable("PrecoEquipamento", "dbo");
                e.HasKey(x => x.PrecoEquipamentoId);
                e.Property(x => x.PrecoEquipamentoId).UseIdentityColumn();

                e.Property(x => x.Valor).HasColumnType("decimal(18,2)");
                e.Property(x => x.Moeda).HasMaxLength(3).IsRequired().HasDefaultValue("BRL");
                e.HasCheckConstraint("CK_PrecoEquipamento_Valor", "[Valor] >= 0");
                e.HasCheckConstraint("CK_PrecoEquipamento_Moeda", "[Moeda] = 'BRL'");

                // Único ativo por par Equipamento×Fornecedor
                e.HasIndex(x => new { x.EquipamentoId, x.FornecedorId })
                 .HasFilter("[Ativo] = 1")
                 .IsUnique()
                 .HasDatabaseName("UX_Preco_Equip_For_Ativo");

                // FKs (sem navegação)
                e.HasOne<Equipamento>().WithMany().HasForeignKey(x => x.EquipamentoId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<Fornecedor>().WithMany().HasForeignKey(x => x.FornecedorId).OnDelete(DeleteBehavior.Restrict);
            });

            // CoberturaContrato
            modelBuilder.Entity<CoberturaContrato>(e =>
            {
                e.ToTable("CoberturaContrato", "dbo");
                e.HasKey(x => x.CoberturaContratoId);
                e.Property(x => x.CoberturaContratoId).UseIdentityColumn();

                e.Property(x => x.PercentualCobertura).HasColumnType("decimal(5,2)");
                e.HasCheckConstraint("CK_CoberturaContrato_Percentual", "[PercentualCobertura] >= 0 AND [PercentualCobertura] <= 100");

                // Única ativa por Sistema×Servico×Fornecedor
                e.HasIndex(x => new { x.SistemaId, x.ServicoId, x.FornecedorId })
                 .HasFilter("[Ativo] = 1")
                 .IsUnique()
                 .HasDatabaseName("UX_Cobertura_Ativa");

                // FKs
                e.HasOne<Sistema>().WithMany().HasForeignKey(x => x.SistemaId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<Servico>().WithMany().HasForeignKey(x => x.ServicoId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<Fornecedor>().WithMany().HasForeignKey(x => x.FornecedorId).OnDelete(DeleteBehavior.Restrict);
            });

            // BonusMulta
            modelBuilder.Entity<BonusMulta>(e =>
            {
                e.ToTable("BonusMulta", "dbo");
                e.HasKey(x => x.BonusMultaId);
                e.Property(x => x.BonusMultaId).UseIdentityColumn();

                e.Property(x => x.Percentual).HasColumnType("decimal(5,2)");
                e.HasCheckConstraint("CK_BonusMulta_Percentual", "[Percentual] >= -5 AND [Percentual] <= 5");
                e.HasCheckConstraint("CK_BonusMulta_Periodo", "[DataInicioPeriodo] <= [DataFimPeriodo]");

                // Ajuda a evitar duplicidades exatas de período por fornecedor
                e.HasIndex(x => new { x.FornecedorId, x.DataInicioPeriodo, x.DataFimPeriodo })
                 .IsUnique()
                 .HasDatabaseName("UX_BonusMulta_Periodo");

                e.HasOne<Fornecedor>().WithMany().HasForeignKey(x => x.FornecedorId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
