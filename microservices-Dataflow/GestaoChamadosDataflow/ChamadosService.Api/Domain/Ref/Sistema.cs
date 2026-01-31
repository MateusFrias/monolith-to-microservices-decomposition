namespace ChamadosService.Api.Domain.Ref
{
    public class Sistema
    {
        public int SistemaId { get; set; }          // identity
        public string Nome { get; set; } = null!;
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
    }
}
