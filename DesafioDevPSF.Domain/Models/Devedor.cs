using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioDevPSF.Domain.Models
{
    public class Devedor
    {

        public string Nome { get; set; }
        public string  Cpf { get; set; }

        public Devedor(string nome, string cpf)
        {
            Nome = nome;
            Cpf = cpf;
        }

        
    }
}
