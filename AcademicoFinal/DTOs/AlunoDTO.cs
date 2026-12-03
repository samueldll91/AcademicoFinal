using System.ComponentModel.DataAnnotations;

namespace Api_Academico.DTOs
{
    public class AlunoDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A matrícula é obrigatória.")]
        [MaxLength(50)]
        public string Matricula { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "A turma é obrigatória.")]
        public int TurmaId { get; set; }
    }
}
