using System.ComponentModel.DataAnnotations;

namespace apiAutenticacao.Models.DTO
{
    public class CadastroEnderecoDTO
    {
        [Required(ErrorMessage = "O usuário é obrigatório")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "O cep é obrigatório")]
        [StringLength(100, MinimumLength = 3)]
        public string Cep { get; set; } = string.Empty;

        [Required(ErrorMessage = "O logradouro é obrigatório")]
        [StringLength(100, MinimumLength = 3)]
        public string Logradouro { get; set; } = string.Empty;

        [Required(ErrorMessage = "O numero é obrigatório")]
        [StringLength(100, MinimumLength = 1)]
        public string Numero { get; set; } = string.Empty;

        public string Complemento { get; set; } = string.Empty;

        [Required(ErrorMessage = "O bairro é obrigatório")]
        [StringLength(350, MinimumLength = 3)]
        public string Bairro { get; set; } = string.Empty;

        [Required(ErrorMessage = "A cidade é obrigatória")]
        [StringLength(100, MinimumLength = 3)]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "O estado é obrigatório")]
        [StringLength(100, MinimumLength = 3)]
        public string Estado { get; set; } = string.Empty;

        [Required(ErrorMessage = "O país é obrigatório")]
        [StringLength(100, MinimumLength = 3)]
        public string Pais { get; set; } = string.Empty;
    }
}
