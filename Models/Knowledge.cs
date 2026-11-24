using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseConhecimentoSimpliss.Models
{
    [Table("Conhecimentos")]
    public class Knowledge
    {
        public int Id { get; set; }

        [Column("IdCategoria")]
        [Required(ErrorMessage = "Selecione uma categoria")]
        public int IdCategory { get; set; }

        [ForeignKey(nameof(IdCategory))]
        public Category? Category { get; set; }

        [Column("IdResponsavel")]
        [Required(ErrorMessage = "O campo Responsável é obrigatório")]
        public int IdUser { get; set; }

        [ForeignKey(nameof(IdUser))]
        public User? User { get; set; }

        [Column("Titulo")]
        [Required(ErrorMessage = "O campo Título é obrigatório")]
        [MaxLength(75, ErrorMessage = "Tamanho máximo de 75 caracteres")]
        public string Title { get; set; } = string.Empty;

        [Column("DescricaoProblema")]
        [Required(ErrorMessage = "O campo Descrição do Problema é obrigatório")]
        public string ProblemDescription { get; set; } = string.Empty;

        [Column("PalavrasChave")]
        [Required(ErrorMessage = "O campo Palavras-chave é obrigatório")]
        [MaxLength(75, ErrorMessage = "Tamanho máximo de 75 caracteres")]
        public string KeyWords { get; set; } = string.Empty;

        [Column("Resposta")]
        [Required(ErrorMessage = "O campo Resposta é obrigatório")]
        public string Answer { get; set; } = string.Empty;

        [Column("SistemaRelacionado")]
        [Required(ErrorMessage = "O campo Sistema Relacionado é obrigatório")]
        [MaxLength(75, ErrorMessage = "Tamanho máximo de 75 caracteres")]
        public string RelatedSystem { get; set; } = string.Empty;

        [Column("Procedimento")]
        [Required(ErrorMessage = "O campo Procedimento é obrigatório")]
        [MaxLength(150, ErrorMessage = "Tamanho máximo de 150 caracteres")]
        public string Procedure { get; set; } = string.Empty;

        [Column("Rota")]
        [Required(ErrorMessage = "O campo Rota é obrigatório")]
        [MaxLength(150, ErrorMessage = "Tamanho máximo de 150 caracteres")]
        public string Route { get; set; } = string.Empty;

        [Column("DataCadastro")]
        [Display(Name = "Data de Cadastro")]
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Column("Ativo")]
        [Display(Name = "Ativo")]
        public bool IsActive { get; set; } = true;
    }
}