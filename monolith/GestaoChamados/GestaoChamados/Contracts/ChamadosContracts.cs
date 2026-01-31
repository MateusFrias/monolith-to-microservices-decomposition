namespace GestaoChamados.Contracts
{
    public record CreateChamadoItem(string Equipamento, int Quantidade);

    public record CreateChamadoRequest(
        string Sistema,
        string Servico,
        string Fornecedor,
        string? Descricao,
        List<CreateChamadoItem>? Itens
    );

    public record CreateChamadoResponse(
        int ChamadoId, DateTime DataAbertura, DateTime? DataFinalizacao,
        int ItensCriados, int FaturasCriadas, decimal TotalFaturado
    );
}
