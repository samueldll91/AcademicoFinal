using System.ComponentModel.DataAnnotations;

namespace Api_Academico.Models
{
    public class Aluno
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Matricula { get; set; } = string.Empty;

        public int TurmaId { get; set; } // chave estrangeira para a turma
        public Turma? Turma { get; set; } // propriedade de navegação para a turma
    }
}
