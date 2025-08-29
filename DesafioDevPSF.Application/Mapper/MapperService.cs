using DesafioDevPSF.Application.DTOs;
using DesafioDevPSF.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioDevPSF.Application.Mapper
{
    public static class MapperService
    {
        public static Divida DividaDtoParaDivida(DividaDto dividaDto)
        {
            var devedor = new Devedor(dividaDto.Titulo.Devedor.Nome, dividaDto.Titulo.Devedor.Cpf);
            var parcelas = new List<Parcela>();
            foreach(var parcela in dividaDto.Titulo.Parcelas)
            {
                parcelas.Add(new Parcela(parcela.Numero, parcela.Vencimento, parcela.Valor));
            }
            var titulo = new Titulo(dividaDto.Titulo.Numero, devedor, parcelas);

            return new Divida(titulo, dividaDto.Multa, dividaDto.Juros);
        }

        public static DividaDto DividaParaDividaDto(Divida divida)
        {
            var devedor = new DevedorDto(divida.Titulo.Devedor.Nome, divida.Titulo.Devedor.Cpf);
            var parcelas = new List<ParcelaDto>();
            foreach (var parcela in divida.Titulo.Parcelas)
            {
                parcelas.Add(new ParcelaDto(parcela.Numero, parcela.Vencimento, parcela.Valor, parcela.RetornaDiasAtraso(), parcela.ValorAtualizado));
            }
            var titulo = new TituloDto(divida.Titulo.Numero, devedor, parcelas, divida.Titulo.RetornaDiasEmAtraso(), divida.Titulo.RetornaValorTotalParcelas());

            return new DividaDto(titulo, divida.Multa, divida.Juros, divida.ValorAtualizado);
        }

        public static List<DividaDto> ListaDividaParaListaDividaDto(List<Divida> dividas)
        {
            var listaDividaDto = new List<DividaDto>();
            foreach(var divida in dividas)
            {
                listaDividaDto.Add(DividaParaDividaDto(divida));
            }

            return listaDividaDto;            
        } 
        
        public static List<Divida> ListaDividaDtoParaListaDivida(List<DividaDto> dividas)
        {
            var listaDivida = new List<Divida>();
            foreach(var divida in dividas)
            {
                listaDivida.Add(DividaDtoParaDivida(divida));
            }

            return listaDivida;            
        }
    }
}
