using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseConhecimentoSimpliss.Models
{
    [Table("Usuarios")]
    public class User
    {
        public int Id { get; set; }

        [Column("Nome")]
        [Required(ErrorMessage = "O campo Nome é obrigatório")]
        [MaxLength(75, ErrorMessage = "Tamanho máximo de 75 caracteres")]
        [MinLength(3, ErrorMessage = "Tamanho mínimo de 3 caracteres")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo CPF é obrigatório")]
        [MaxLength(14, ErrorMessage = "Tamanho máximo de 14 caracteres")]
        [MinLength(14, ErrorMessage = "Tamanho máximo de 14 caracteres")]
        public string Cpf { get; set; } = string.Empty;

        [Column("Senha")]
        [Required(ErrorMessage = "O campo Senha é obrigatório")]
        [MinLength(6, ErrorMessage = "Tamanho mínimo de 6 caracteres")]
        public string Password { get; set; } = string.Empty;

        [Column("Ativo")]
        public bool IsActive { get; set; } = true;
    }
}
