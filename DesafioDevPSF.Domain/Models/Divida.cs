using DesafioDevPSF.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioDevPSF.Domain.Models
{
    public class Divida 
    {
        public Titulo Titulo { get; set; }
        public int Multa { get; set; }
        public int Juros { get; set; }
        private decimal JurosTotal { get; set; }
        private decimal MultaTotal { get; set; }
        public decimal ValorAtualizado { get; set; } 
        public Divida(Titulo titulo, int multa, int juros)
        {
            Titulo = titulo;
            Multa = multa;
            Juros = juros;
            CalcularJurosDasParcelas(juros);
            JurosTotal = Titulo.Parcelas.Sum(p => p.RetornaJurosParcela());
            MultaTotal = CalcularMulta(multa);
            ValorAtualizado = Titulo.RetornaValorTotalParcelas() + JurosTotal + MultaTotal;
        }

        private void CalcularJurosDasParcelas(int juros)
        {
            foreach (var parcela in Titulo.Parcelas)
            {
                parcela.CalcularJurosParcela(juros);
            }
        }

        private decimal CalcularMulta(int multa)
        {
            var percentualMulta = (decimal)multa / 100m;
            return Titulo.RetornaValorTotalParcelas() * percentualMulta;
        }



    }
}
