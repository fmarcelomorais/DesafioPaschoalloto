using DesafioDevPSF.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioDevPSF.Domain.Interfaces
{
    public interface IDividaRepository
    {
        Task<Divida> AddDivida(Divida divida);
        Task<List<Divida>> ObterDividas();
        Task<Divida> ObterDivida(int numeroTitulo);
    }
}
