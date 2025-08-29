using DesafioDevPSF.Domain.Interfaces;
using DesafioDevPSF.Domain.Models;
using DesafioDevPSF.Infraestrutura.Database;

namespace DesafioDevPSF.Infraestrutura.Repository
{
    public class DividaRepository : IDividaRepository
    {
        private readonly IDbDesafio _database;
        public DividaRepository(IDbDesafio database)
        {
            _database = database;
        }

        public async Task<Divida> AddDivida(Divida divida)
        {

            var dividaAdicionada = await _database.AddDivida(divida);
            return dividaAdicionada;
        }

        public async Task<Divida> ObterDivida(int numeroTitulo)
        {
            var dividaas = await ObterDividas();
            return dividaas.Where(d => d.Titulo.Numero.Equals(numeroTitulo))?.FirstOrDefault();
        }

        public Task<List<Divida>> ObterDividas()
        {
            return _database.ObterDividas();
        }
    }
}
