using Api_Academico.Data;
using Api_Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Academico.Repositories
{
    public class TurmaRepository : ITurmaRepository
    {
        private readonly AppDbContext _context;

        public TurmaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Turma>> GetAll()
        {
            return await _context.Turmas.AsNoTracking().ToListAsync();
        }

        public async Task<Turma?> GetById(int id)
        {
            return await _context.Turmas.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task Add(Turma turma)
        {
            _context.Turmas.Add(turma);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Turma turma)
        {
            _context.Turmas.Update(turma);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Turma turma)
        {
            _context.Turmas.Remove(turma);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteAlunos(int turmaId)
        {
            return await _context.Alunos.AnyAsync(a => a.TurmaId == turmaId);
        }

        public async Task<bool> ExisteProfessores(int turmaId)
        {
            return await _context.ProfessorTurmas.AnyAsync(pt => pt.TurmaId == turmaId);
        }
    }
}
