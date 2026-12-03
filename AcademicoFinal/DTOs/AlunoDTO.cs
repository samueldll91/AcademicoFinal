using System.ComponentModel.DataAnnotations;

namespace Api_Academico.DTOs
{
    public class AlunoDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome é obrigatório.")]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A Matrícula é obrigatória.")]
        [MaxLength(50)]
        public string Matricula { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "A Turma é obrigatória.")]
        public int TurmaId { get; set; }
    }
}
