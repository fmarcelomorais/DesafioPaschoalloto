using DesafioDevPSF.Domain.Models;

namespace DesafioDevPSF.Infraestrutura.Database
{
    public interface IDbDesafio
    {
        Task<Divida> AddDivida(Divida divida);
        Task<List<Divida>> ObterDividas();
    }
}
