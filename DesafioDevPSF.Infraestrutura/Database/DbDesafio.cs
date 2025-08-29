using DesafioDevPSF.Domain.Models;

namespace DesafioDevPSF.Infraestrutura.Database
{
    public class DbDesafio : IDbDesafio
    {
        public List<Divida> Dividas { get; set; } = [];

        public async Task<Divida> AddDivida(Divida divida)
        {
             Dividas.Add(divida);

            if (Dividas?.Any(d => d.Titulo.Numero == divida.Titulo.Numero) != null) 
                return divida;

            return null; 
        }

        public async Task<List<Divida>> ObterDividas()
        {
            return Dividas;
        }        
    }
}
