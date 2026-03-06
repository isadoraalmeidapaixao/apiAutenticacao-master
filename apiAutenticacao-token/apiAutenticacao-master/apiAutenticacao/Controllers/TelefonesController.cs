using apiAutenticacao.Data;
using apiAutenticacao.Models;
using apiAutenticacao.Models.DTO;
using apiAutenticacao.Models.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace apiAutenticacao.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TelefonesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TelefonesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarTelefone([FromBody] CriarTelefoneDTO dadosCriarTelefone)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var telefone = new Telefone
            {
                Numero = dadosCriarTelefone.Numero,
                UsuarioId = usuarioId
            };

            await _context.Telefones.AddAsync(telefone);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Telefone cadastrado com sucesso."
            });
        }

        [HttpGet]
        public async Task<IActionResult> ListarTelefones()
        {
            int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var telefones = await _context.Telefones
                .Where(t => t.UsuarioId == usuarioId)
                .Select(t => new TelefoneResponseDTO
                {
                    Id = t.Id,
                    Numero = t.Numero,

                })
                .ToListAsync();

            return Ok(telefones);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarTelefone(int id)
        {
            int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var telefone = await _context.Telefones
                .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId);

            if (telefone == null)
                return NotFound(new
                {
                    message = "Telefone não encontrado."
                });

            _context.Telefones.Remove(telefone);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
