using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Api_Academico.Models
{
    public class Professor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Matricula { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Precision(10, 2)]
        public decimal Salario { get; set; }

        public ICollection<ProfessorTurma> ProfessorTurmas { get; set; } = new List<ProfessorTurma>(); // vínculos com turmas
    }
}
