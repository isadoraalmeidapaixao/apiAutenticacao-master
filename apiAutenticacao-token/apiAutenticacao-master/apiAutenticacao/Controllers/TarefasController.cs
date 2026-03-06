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
    public class TarefasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TarefasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CadastrarTarefaAsync([FromBody] CriarTarefaDTO dadosCriarTarefa)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            int usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var tarefa = new Tarefa
            {
                Titulo = dadosCriarTarefa.Titulo,
                UsuarioId = usuarioId
            };

            await _context.Tarefas.AddAsync(tarefa);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Tarefa cadastrada com sucesso."
            });
        }


        



    }
}
