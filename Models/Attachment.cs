using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseConhecimentoSimpliss.Models
{
    [Table("Anexos")]
    public class Attachment
    {
        public int Id { get; set; }

        [Column("IdConhecimento")]
        public int IdKnowledge { get; set; }

        [Column("Nome")]
        [Required(ErrorMessage = "O nome do anexo é obrigatório.")]
        [MaxLength(255, ErrorMessage = "O nome do anexo deve ter no máximo 255 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Column("ConteudoBase64")]
        [Required(ErrorMessage = "O conteúdo em Base64 é obrigatório.")]
        public string Base64Data { get; set; } = string.Empty;
    }
}
