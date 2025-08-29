using DesafioDevPSF.Application.DTOs;
using DesafioDevPSF.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DesafioDevPSF.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TituloController : ControllerBase
    {
        private readonly IDividaService _dividaService;
        public TituloController(IDividaService service)
        {
            _dividaService = service;
        }

        [HttpPost]
        public async Task<IActionResult> IncluiTitulo(DividaDto divida)
        {

            if(ModelState.IsValid)
            {
                var dividaAdicionada = await _dividaService.AddDivida(divida);

                if (dividaAdicionada != null)
                    return Ok(new { Mensagem = " Divida Adicionada á Lista de Dividas"});

                return BadRequest(new { Mensagem = "Não foi possivel adicionar a Divida. Tente novamente." });
            }

            return BadRequest(ModelState);
        }

        [HttpGet]
        public async Task<IActionResult> ListaTitulos()
        { 
            var dividas = await _dividaService.ObterListagens();

            if (dividas.Any())
                return Ok(new { Mensagem = "Lista de Dividas", Conteudo = dividas });

            return BadRequest(new { Mensagem = "Lista Divida vazia" });
        }

        [HttpGet("{numeroTitulo}")]
        public async Task<IActionResult> ListaTitulo(int numeroTitulo)
        {
            var dividas = await _dividaService.ObterListagem(numeroTitulo);

            if(dividas != null) 
                return Ok(new { Mensagem =  "Divida encontrada", Conteudo = dividas});

            return BadRequest(new { Mensagem = "Divida não encontrada"});
        }
    }
}
