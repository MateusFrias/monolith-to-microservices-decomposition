namespace GestaoChamados.Domain
{
    public class FaturamentoItemChamado
    {
        public int FaturamentoItemChamadoId { get; set; }   // identity
        public int ItemChamadoId { get; set; }              // FK único -> ItemChamado

        public decimal PrecoUnitarioAplicado { get; set; }  // >= 0
        public decimal PercentualCobertura { get; set; }    // 0..100
        public decimal PercentualBonusMulta { get; set; }   // -5..+5
        public decimal ValorTotal { get; set; }             // >= 0
        public string Moeda { get; set; } = "BRL";          // fixo BRL

        public DateTime EmitidaEm { get; set; } = DateTime.UtcNow;
        public DateTime? DataPagamento { get; set; }        // << novo
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        public ItemChamado? ItemChamado { get; set; }
    }
}
