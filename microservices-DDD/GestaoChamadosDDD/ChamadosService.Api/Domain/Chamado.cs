namespace ChamadosService.Api.Domain
{
    public class Chamado
    {
        public int ChamadoId { get; set; }
        public int SistemaId { get; set; }
        public int ServicoId { get; set; }
        public int FornecedorId { get; set; }
        public string? Descricao { get; set; }
        public DateTime DataAbertura { get; set; } = DateTime.UtcNow;
        public DateTime? DataFinalizacao { get; set; }           
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }

        public ICollection<ItemChamado> Itens { get; set; } = new List<ItemChamado>();
    }
}
