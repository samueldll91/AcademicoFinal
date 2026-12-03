using Api_Academico.Data;
using Api_Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Academico.Repositories
{
    public class ProfessorTurmaRepository : IProfessorTurmaRepository
    {
        private readonly AppDbContext _context;

        public ProfessorTurmaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProfessorTurma>> GetAll()
        {
            return await _context.ProfessorTurmas.AsNoTracking().ToListAsync();
        }

        public async Task<ProfessorTurma?> GetById(int professorId, int turmaId)
        {
            return await _context.ProfessorTurmas
                .FirstOrDefaultAsync(pt => pt.ProfessorId == professorId && pt.TurmaId == turmaId);
        }

        public async Task Add(ProfessorTurma professorTurma)
        {
            _context.ProfessorTurmas.Add(professorTurma);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(ProfessorTurma professorTurma)
        {
            _context.ProfessorTurmas.Remove(professorTurma);
            await _context.SaveChangesAsync();
        }
    }
}
