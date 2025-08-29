using DesafioDevPSF.Application.DTOs;
using DesafioDevPSF.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioDevPSF.Application.Interfaces
{
    public interface IDividaService
    {
        Task<DividaDto> AddDivida(DividaDto divida);
        Task<List<DividaDto>> ObterDividas();
        Task<DividaDto> ObterDivida(int numeroTitulo);
        Task<ViewModelListagem> ObterListagem(int numeroTitulo);
        Task<List<ViewModelListagem>> ObterListagens();
    }
}
