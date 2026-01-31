using FornecedorService.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace FornecedorService.Api.Data
{
    public class FornecedorDbContext : DbContext
    {
        public FornecedorDbContext(DbContextOptions<FornecedorDbContext> options) : base(options) { }
        public DbSet<Fornecedor> Fornecedores => Set<Fornecedor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fornecedor>(e =>
            {
                e.ToTable("Fornecedor", "dbo");
                e.HasKey(x => x.FornecedorId);
                e.Property(x => x.FornecedorId).UseIdentityColumn();
                e.Property(x => x.RazaoSocial).HasMaxLength(160).IsRequired();
                e.Property(x => x.CriadoEm).HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
