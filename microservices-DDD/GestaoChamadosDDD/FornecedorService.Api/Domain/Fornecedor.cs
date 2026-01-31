namespace FornecedorService.Api.Domain
{
    public class Fornecedor
    {
        public int FornecedorId { get; set; }       // identity
        public string RazaoSocial { get; set; } = null!;
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
    }
}
