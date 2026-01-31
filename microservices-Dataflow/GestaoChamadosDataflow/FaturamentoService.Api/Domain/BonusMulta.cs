namespace FaturamentoService.Api.Domain
{
    public class BonusMulta
    {
        public int BonusMultaId { get; set; }
        public int FornecedorId { get; set; }
        public DateTime DataInicioPeriodo { get; set; }
        public DateTime DataFimPeriodo { get; set; }
        public decimal Percentual { get; set; }
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    }
}
