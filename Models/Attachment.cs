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
        public string Name { get; set; } = string.Empty;

        [Column("ConteudoBase64")]
        public string Base64Data { get; set; } = string.Empty;
    }
}
