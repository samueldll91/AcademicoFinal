using Api_Academico.Data;
using Api_Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Academico.Repositories
{
    public class ProfessorRepository : IProfessorRepository
    {
        private readonly AppDbContext _context;

        public ProfessorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Professor>> GetAll()
        {
            return await _context.Professores.AsNoTracking().ToListAsync();
        }

        public async Task<Professor?> GetById(int id)
        {
            return await _context.Professores.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task Add(Professor professor)
        {
            _context.Professores.Add(professor);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Professor professor)
        {
            _context.Professores.Update(professor);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Professor professor)
        {
            _context.Professores.Remove(professor);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteMatricula(string matricula, int? ignorarId = null)
        {
            return await _context.Professores
                .AnyAsync(p => p.Matricula == matricula && (ignorarId == null || p.Id != ignorarId));
        }

        public async Task<bool> ExisteTurmas(int professorId)
        {
            return await _context.ProfessorTurmas.AnyAsync(pt => pt.ProfessorId == professorId);
        }
    }
}
