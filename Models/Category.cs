using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseConhecimentoSimpliss.Models
{
    [Table(name: "Categorias")]
    public class Category
    {
        public int Id { get; set; }

        [Column(name: "Nome")]
        [Required(ErrorMessage = "O campo Nome é obrigatório")]
        [MaxLength(45, ErrorMessage = "Tamanho máximo de 45 caracteres")]
        [MinLength(4, ErrorMessage = "Tamanho mínimo de 4 caracteres")]
        public string Name { get; set; } = string.Empty;

        [Column(name: "Descricao")]
        [MaxLength(150, ErrorMessage = "Tamanho máximo de 150 caracteres")]
        public string? Description { get; set; }
    }
}
