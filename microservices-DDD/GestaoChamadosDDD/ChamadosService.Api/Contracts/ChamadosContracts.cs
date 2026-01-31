namespace ChamadosService.Api.Contracts
{
    public record CreateChamadoItem(string EquipamentoNome, int Quantidade);

    public record CreateChamadoRequest(
        string SistemaNome,
        string ServicoNome,
        string FornecedorRazaoSocial,
        string? Descricao,
        List<CreateChamadoItem>? Itens
    );

    public record CreateChamadoResponse(
        int ChamadoId,
        DateTime DataAbertura,
        DateTime? DataFinalizacao,
        int ItensCriados,
        int FaturasCriadas,
        decimal TotalFaturado
    );
}
