namespace apiAutenticacao.Models.DTO
{
    public class UsuarioComEnderecosDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public List<EnderecoDTO> Enderecos { get; set; } = new();
    }
}

