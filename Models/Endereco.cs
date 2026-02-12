using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace apiAutenticacao.Models
{
    [Table("Enderecos")]
    public class Endereco
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O cep é um campo obrigatório")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "O cep deve ter entre 2 e 20 caracteres")]
        public string Cep {get; set; }


        [Required(ErrorMessage = "O logradouro é um campo obrigatório")]
        [StringLength(350, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 350 caracteres")]
        public string Logradouro { get; set; }


        [Required(ErrorMessage = "O número é um campo obrigatório")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "O número deve ter entre 2 e 50 caracteres")]
        public string Numero { get; set; }

        [StringLength(350, MinimumLength = 2, ErrorMessage = "O complemento deve ter entre 2 e 350 caracteres")]
        public string Complemento { get; set; } = string.Empty;


        [Required(ErrorMessage = "O bairro é um campo obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres")]
        public string Bairro { get; set; }

        [Required(ErrorMessage = "A cidade é um campo obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "A cidade deve ter entre 2 e 100 caracteres")]
        public string Cidade { get; set; }

        [Required(ErrorMessage = "O estado é um campo obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O estado deve ter entre 2 e 100 caracteres")]
        public string Estado { get; set; }
        [Required(ErrorMessage = "O país é um campo obrigatório")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "O país deve ter entre 2 e 100 caracteres")]
        public string Pais { get; set; }

        public int UsuarioId { get; set; }
        [JsonIgnore]
        public Usuario Usuario { get; set; }


    }
}
