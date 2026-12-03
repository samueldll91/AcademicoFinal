using System.ComponentModel.DataAnnotations;

namespace Api_Academico.DTOs
{
    public class ProfessorDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "A matrícula é obrigatória.")]
        [MaxLength(50)]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Range(0, 99999999.99, ErrorMessage = "O salário deve ser maior ou igual a zero.")]
        public decimal Salario { get; set; }
    }
}
