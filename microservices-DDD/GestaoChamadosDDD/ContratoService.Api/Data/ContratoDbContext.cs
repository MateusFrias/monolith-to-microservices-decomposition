using Microsoft.EntityFrameworkCore;
using ContratoService.Api.Domain;

namespace ContratoService.Api.Data
{
    public class ContratoDbContext : DbContext
    {
        public ContratoDbContext(DbContextOptions<ContratoDbContext> options)
            : base(options)
        {
        }

        public DbSet<CoberturaContrato> CoberturasContrato { get; set; }
        public DbSet<PrecoEquipamento> PrecosEquipamento { get; set; }
        public DbSet<BonusMulta> BonusMultas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // PrecoEquipamento
            modelBuilder.Entity<PrecoEquipamento>(e =>
            {
                e.ToTable("PrecoEquipamento", "dbo");
                e.HasKey(x => x.PrecoEquipamentoId);
                e.Property(x => x.PrecoEquipamentoId).UseIdentityColumn();

                e.Property(x => x.EquipamentoId).IsRequired();
                e.Property(x => x.FornecedorId).IsRequired();

                e.Property(x => x.Valor).HasColumnType("decimal(18,2)");
                e.Property(x => x.Moeda).HasMaxLength(3).IsRequired().HasDefaultValue("BRL");

                e.HasCheckConstraint("CK_PrecoEquipamento_Valor", "[Valor] >= 0");
                e.HasCheckConstraint("CK_PrecoEquipamento_Moeda", "[Moeda] = 'BRL'");

                e.HasIndex(x => new { x.EquipamentoId, x.FornecedorId })
                 .HasFilter("[Ativo] = 1")
                 .IsUnique()
                 .HasDatabaseName("UX_Preco_Equip_For_Ativo");
            });

            // CoberturaContrato
            modelBuilder.Entity<CoberturaContrato>(e =>
            {
                e.ToTable("CoberturaContrato", "dbo");
                e.HasKey(x => x.CoberturaContratoId);
                e.Property(x => x.CoberturaContratoId).UseIdentityColumn();

                e.Property(x => x.SistemaId).IsRequired();
                e.Property(x => x.ServicoId).IsRequired();
                e.Property(x => x.FornecedorId).IsRequired();

                e.Property(x => x.PercentualCobertura).HasColumnType("decimal(5,2)");
                e.HasCheckConstraint("CK_CoberturaContrato_Percentual", "[PercentualCobertura] >= 0 AND [PercentualCobertura] <= 100");

                e.HasIndex(x => new { x.SistemaId, x.ServicoId, x.FornecedorId })
                 .HasFilter("[Ativo] = 1")
                 .IsUnique()
                 .HasDatabaseName("UX_Cobertura_Ativa");
            });

            // BonusMulta
            modelBuilder.Entity<BonusMulta>(e =>
            {
                e.ToTable("BonusMulta", "dbo");
                e.HasKey(x => x.BonusMultaId);
                e.Property(x => x.BonusMultaId).UseIdentityColumn();

                e.Property(x => x.FornecedorId).IsRequired();

                e.Property(x => x.Percentual).HasColumnType("decimal(5,2)");
                e.HasCheckConstraint("CK_BonusMulta_Percentual", "[Percentual] >= -5 AND [Percentual] <= 5");
                e.HasCheckConstraint("CK_BonusMulta_Periodo", "[DataInicioPeriodo] <= [DataFimPeriodo]");

                e.HasIndex(x => new { x.FornecedorId, x.DataInicioPeriodo, x.DataFimPeriodo })
                 .IsUnique()
                 .HasDatabaseName("UX_BonusMulta_Periodo");
            });
        }
    }
}
