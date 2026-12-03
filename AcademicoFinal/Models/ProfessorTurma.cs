namespace Api_Academico.Models
{
    public class ProfessorTurma
    {
        public int ProfessorId { get; set; } // chave estrangeira para o professor
        public Professor? Professor { get; set; }

        public int TurmaId { get; set; } // chave estrangeira para a turma
        public Turma? Turma { get; set; }
    }
}
