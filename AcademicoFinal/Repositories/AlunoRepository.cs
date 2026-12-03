using Api_Academico.Data;
using Api_Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Academico.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly AppDbContext _context;

        public AlunoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Aluno>> GetAll()
        {
            return await _context.Alunos.AsNoTracking().ToListAsync();
        }

        public async Task<Aluno?> GetById(int id)
        {
            return await _context.Alunos.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task Add(Aluno aluno)
        {
            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Aluno aluno)
        {
            _context.Alunos.Update(aluno);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Aluno aluno)
        {
            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteMatricula(string matricula, int? ignorarId = null)
        {
            return await _context.Alunos
                .AnyAsync(a => a.Matricula == matricula && (ignorarId == null || a.Id != ignorarId));
        }
    }
}
