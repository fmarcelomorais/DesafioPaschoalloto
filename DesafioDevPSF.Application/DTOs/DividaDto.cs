namespace DesafioDevPSF.Application.DTOs
{
    public record DividaDto(TituloDto Titulo, int Multa, int Juros, decimal ValorAtualizado);
    public record DevedorDto(string Nome, string Cpf);
    public record ParcelaDto(int Numero, DateTime Vencimento, decimal Valor, int DiasAtraso, decimal ValorAtualizado);
    public record TituloDto(int Numero, DevedorDto Devedor, List<ParcelaDto> Parcelas, int DiasEmAtraso, decimal ValorTotalParcelas);
    public record ViewModelListagem(
        int NumeroTitulo, 
        string NomeDevedor, 
        int QuantidadeParcelas,
        decimal ValorOriginal, 
        int DiasEmAtraso, 
        decimal ValorAtualizado,
        List<ParcelaDto> parcelas
     );
    
    
}
