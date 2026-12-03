using System.ComponentModel.DataAnnotations;

namespace Api_Academico.Models
{
    public class Turma
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string NivelEnsino { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Serie { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Turno { get; set; } = string.Empty;

        public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>(); // alunos da turma
        public ICollection<ProfessorTurma> ProfessorTurmas { get; set; } = new List<ProfessorTurma>(); // vínculos com professores
    }
}
