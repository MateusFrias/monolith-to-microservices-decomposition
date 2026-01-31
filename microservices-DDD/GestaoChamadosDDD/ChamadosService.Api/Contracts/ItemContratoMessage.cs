namespace ChamadosService.Api.Contracts
{
    public class ItemChamadoMessage
    {
        public int ItemChamadoId { get; set; }
        public int ChamadoId { get; set; }
        public int SistemaId { get; set; }
        public int ServicoId { get; set; }
        public int FornecedorId { get; set; }
        public int EquipamentoId { get; set; }
        public int Quantidade { get; set; }
    }
}
