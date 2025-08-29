using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioDevPSF.Domain.Models
{
    public class Parcela
    {

        public int Numero {  get; set; }
        public DateTime Vencimento { get; set; }
        public decimal Valor {  get; set; }
        public decimal ValorAtualizado { get; set; }
        private int DiasAtraso { get; set; }
        private decimal JurosParcela { get; set; }
        
        public Parcela(int numero, DateTime vencimento, decimal valor)
        {
            Numero = numero;
            Vencimento = vencimento;
            Valor = valor;
            var diasAtraso = (DateTime.Today - Vencimento).Days;
            DiasAtraso = diasAtraso < 1 ? 0 : diasAtraso;
            
        }

        public int RetornaDiasAtraso()
            => DiasAtraso;
        public decimal RetornaJurosParcela()
            => JurosParcela;
        public void CalcularJurosParcela(decimal juros)
        {
            var jurosDia = (juros / 100m) / 30m;
            JurosParcela = Math.Round(jurosDia * DiasAtraso * Valor, 2);
            ValorAtualizado = Math.Round(Valor + JurosParcela, 2);
        }
 
    }
}
