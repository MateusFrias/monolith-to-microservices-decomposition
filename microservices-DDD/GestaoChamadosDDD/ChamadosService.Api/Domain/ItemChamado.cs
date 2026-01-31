namespace ChamadosService.Api.Domain
{
    public class ItemChamado
    {
        public int ItemChamadoId { get; set; }
        public int ChamadoId { get; set; }
        public int EquipamentoId { get; set; }
        public int Quantidade { get; set; }

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }

        public Chamado? Chamado { get; set; }
    }
}
