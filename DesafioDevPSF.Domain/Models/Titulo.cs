namespace DesafioDevPSF.Domain.Models
{
    public class Titulo
    {
        public int Numero { get; set; }
        public Devedor Devedor { get; set; }
        public List<Parcela> Parcelas { get; set; }
        private int DiasEmAtraso { get; set; }
        private decimal ValorTotalParcelas { get; set; }
        public Titulo(int numero, Devedor devedor, List<Parcela> parcelas)
        {
            Numero = numero;
            Devedor = devedor;
            Parcelas = parcelas;
            DiasEmAtraso = parcelas.Max(p => p.RetornaDiasAtraso());
            ValorTotalParcelas = parcelas.Sum(p => p.Valor);
        }

        public int RetornaDiasEmAtraso()
            => DiasEmAtraso;
        public decimal RetornaValorTotalParcelas()
            => ValorTotalParcelas;

       

    }
}
