using apiAutenticacao.Models.DTO;
using apiAutenticacao.Services;
using Microsoft.AspNetCore.Mvc;

namespace apiAutenticacao.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnderecosController : ControllerBase
    {
        private readonly EnderecoService _enderecoService;

        public EnderecosController(EnderecoService enderecoService)
        {
            _enderecoService = enderecoService;
        }

        [HttpPost("cadastrar")]
        public async Task<IActionResult> CadastrarEndereco(
            [FromBody] CadastroEnderecoDTO dadosEndereco)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response =
                await _enderecoService.CadastrarEnderecoAsync(dadosEndereco);

            if (response.Erro)
                return BadRequest(response);

            return Ok(response);
        }

    }
}
