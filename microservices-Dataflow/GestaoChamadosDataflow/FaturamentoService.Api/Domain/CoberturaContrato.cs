namespace FaturamentoService.Api.Domain
{
    public class CoberturaContrato
    {
        public int CoberturaContratoId { get; set; }
        public int SistemaId { get; set; }
        public int ServicoId { get; set; }
        public int FornecedorId { get; set; }
        public decimal PercentualCobertura { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    }
}
