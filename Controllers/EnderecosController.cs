using apiAutenticacao.Data;
using apiAutenticacao.Models;
using apiAutenticacao.Models.DTO;
using apiAutenticacao.Models.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace apiAutenticacao.Controllers
{
    [Route("api/enderecos")]
    [ApiController]
    [Authorize]
    public class EnderecosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnderecosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CriarEndereco([FromBody] EnderecoCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Pega o ID do usuário autenticado (do token)
            var usuarioId = int.Parse(User.FindFirst("id")!.Value);

            var endereco = new Endereco
            {
                Cep = dto.Cep,
                Logradouro = dto.Logradouro,
                Numero = dto.Numero,
                Complemento = dto.Complemento,
                Bairro = dto.Bairro,
                Cidade = dto.Cidade,
                Estado = dto.Estado,
                Pais = dto.Pais,
                UsuarioId = usuarioId
            };

            _context.Enderecos.Add(endereco);
            await _context.SaveChangesAsync();

            return Ok(new ResponseDTO<EnderecoResponseDTO>
            {
                Erro = false,
                Message = "Endereço cadastrado com sucesso",
                Data = new EnderecoResponseDTO
                {
                    Id = endereco.Id,
                    Cep = endereco.CEP,
                    Logradouro = endereco.Logradouro,
                    Numero = endereco.Numero,
                    Complemento = endereco.Complemento,
                    Bairro = endereco.Bairro,
                    Cidade = endereco.Cidade,
                    Estado = endereco.Estado,
                    Pais = endereco.Pais
                }
            });
        }
    }
}
