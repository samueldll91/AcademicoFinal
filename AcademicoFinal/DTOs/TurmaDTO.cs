using System.ComponentModel.DataAnnotations;

namespace Api_Academico.DTOs
{
    public class TurmaDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nível de ensino é obrigatório.")]
        [MaxLength(30)]
        public string NivelEnsino { get; set; } = string.Empty;

        [Required(ErrorMessage = "A série é obrigatória.")]
        [MaxLength(30)]
        public string Serie { get; set; } = string.Empty;

        [Required(ErrorMessage = "O turno é obrigatório.")]
        [MaxLength(50)]
        public string Turno { get; set; } = string.Empty;
    }
}
