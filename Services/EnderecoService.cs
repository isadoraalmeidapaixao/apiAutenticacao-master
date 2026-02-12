using apiAutenticacao.Data;
using apiAutenticacao.Models;
using apiAutenticacao.Models.DTO;
using apiAutenticacao.Models.Response;
using Microsoft.EntityFrameworkCore;

namespace apiAutenticacao.Services
{
    public class EnderecoService
    {
        private readonly AppDbContext _context;

        public EnderecoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseCadastro> CadastrarEnderecoAsync(
            CadastroEnderecoDTO dados)
        {
            Usuario? usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Id == dados.UsuarioId);

            if (usuario == null)
            {
                return new ResponseCadastro
                {
                    Erro = true,
                    Message = "Usuário não encontrado"
                };
            }

            Endereco endereco = new()
            {
                Cep = dados.Cep,
                Logradouro = dados.Logradouro,
                Numero = dados.Numero,
                Complemento = dados.Complemento,
                Bairro = dados.Bairro,
                Cidade = dados.Cidade,
                Estado = dados.Estado,
                Pais = dados.Pais,
                UsuarioId = dados.UsuarioId
            };

            _context.Enderecos.Add(endereco);
            await _context.SaveChangesAsync();

            return new ResponseCadastro
            {
                Erro = false,
                Message = "Endereço cadastrado com sucesso"
            };
        }




    }
}
