using Microsoft.EntityFrameworkCore;
using FaturamentoService.Api.Domain;

namespace FaturamentoService.Api.Data
{
    public class FaturamentoDbContext : DbContext
    {
        public FaturamentoDbContext(DbContextOptions<FaturamentoDbContext> options)
            : base(options)
        {
        }

        public DbSet<FaturamentoItemChamado> FaturamentoItensChamado { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // FaturamentoItemChamado
            modelBuilder.Entity<FaturamentoItemChamado>(e =>
            {
                e.ToTable("FaturamentoItemChamado", "dbo");
                e.HasKey(x => x.FaturamentoItemChamadoId);
                e.Property(x => x.FaturamentoItemChamadoId).UseIdentityColumn();

                e.Property(x => x.ItemChamadoId).IsRequired();

                e.Property(x => x.PrecoUnitarioAplicado).HasColumnType("decimal(18,2)");
                e.Property(x => x.PercentualCobertura).HasColumnType("decimal(5,2)");
                e.Property(x => x.PercentualBonusMulta).HasColumnType("decimal(5,2)");
                e.Property(x => x.ValorTotal).HasColumnType("decimal(18,2)");

                e.Property(x => x.Moeda).HasMaxLength(3).IsRequired().HasDefaultValue("BRL");
                e.Property(x => x.EmitidaEm).HasDefaultValueSql("GETUTCDATE()");
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");

                e.HasCheckConstraint("CK_Fat_PrecoUnitario", "[PrecoUnitarioAplicado] >= 0");
                e.HasCheckConstraint("CK_Fat_ValorTotal", "[ValorTotal] >= 0");
                e.HasCheckConstraint("CK_Fat_Cobertura", "[PercentualCobertura] >= 0 AND [PercentualCobertura] <= 100");
                e.HasCheckConstraint("CK_Fat_Bonus", "[PercentualBonusMulta] >= -5 AND [PercentualBonusMulta] <= 5");
                e.HasCheckConstraint("CK_Fat_Moeda", "[Moeda] = 'BRL'");

                e.HasIndex(x => x.ItemChamadoId)
                 .IsUnique()
                 .HasDatabaseName("UX_FaturamentoItemChamado_Item");
            });
        }
    }
}
