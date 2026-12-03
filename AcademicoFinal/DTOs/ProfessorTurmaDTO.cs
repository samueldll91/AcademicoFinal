using System.ComponentModel.DataAnnotations;

namespace Api_Academico.DTOs
{
    public class ProfessorTurmaDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "O professor é obrigatório.")]
        public int ProfessorId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "A turma é obrigatória.")]
        public int TurmaId { get; set; }
    }
}
