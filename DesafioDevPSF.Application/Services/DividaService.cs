using DesafioDevPSF.Application.DTOs;
using DesafioDevPSF.Application.Interfaces;
using DesafioDevPSF.Domain.Interfaces;
using DesafioDevPSF.Application.Mapper;

namespace DesafioDevPSF.Application.Services
{
    public class DividaService : IDividaService
    {
        private readonly IDividaRepository _repository;
        public DividaService(IDividaRepository repository)
        {
            _repository = repository;
        }
        public async Task<DividaDto> AddDivida(DividaDto dividaDto)
        {
            var divida = MapperService.DividaDtoParaDivida(dividaDto);

            return MapperService.DividaParaDividaDto(await _repository.AddDivida(divida));
        }

        public async Task<DividaDto> ObterDivida(int numeroTitulo)
        {
            var divida = await _repository.ObterDivida(numeroTitulo);
            return MapperService.DividaParaDividaDto(divida);
        }

        public async Task<List<DividaDto>> ObterDividas()
        {
            var dividas = await _repository.ObterDividas();
            return MapperService.ListaDividaParaListaDividaDto(dividas);
        }

        private async Task<List<ViewModelListagem>> MapearListagens(List<DividaDto> listaDeDvidas)
        {
            var listagens = new List<ViewModelListagem>();

            foreach (var divida in listaDeDvidas)
            {
                var listagem = new ViewModelListagem(
                    divida.Titulo.Numero,
                    divida.Titulo.Devedor.Nome,
                    divida.Titulo.Parcelas.Count,
                    divida.Titulo.ValorTotalParcelas,
                    divida.Titulo.DiasEmAtraso,
                    divida.ValorAtualizado,
                    divida.Titulo.Parcelas
                 );

                listagens.Add(listagem);
            }

            return listagens;
        }

        public async Task<List<ViewModelListagem>> ObterListagens()
        {
            var divida = await ObterDividas();
            var listagens = await MapearListagens(divida);

            return listagens;
        }
        public async Task<ViewModelListagem> ObterListagem(int numeroTitulo)
        {
            var divida = await ObterDividas();
            var listagem = await MapearListagens(divida);

            return listagem?.Where(l => l.NumeroTitulo.Equals(numeroTitulo))?.FirstOrDefault();
        }
    }
}
