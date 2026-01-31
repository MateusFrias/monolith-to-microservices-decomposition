namespace FaturamentoService.Api.Domain
{
    public class PrecoEquipamento
    {
        public int PrecoEquipamentoId { get; set; }
        public int EquipamentoId { get; set; }
        public int FornecedorId { get; set; }
        public decimal Valor { get; set; }
        public string Moeda { get; set; } = "BRL";
        public bool Ativo { get; set; } = true;
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    }
}
