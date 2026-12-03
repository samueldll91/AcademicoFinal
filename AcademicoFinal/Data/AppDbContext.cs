using Api_Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Api_Academico.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Professor> Professores { get; set; }
        public DbSet<Turma> Turmas { get; set; }
        public DbSet<ProfessorTurma> ProfessorTurmas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Matrícula única
            modelBuilder.Entity<Aluno>()
                .HasIndex(a => a.Matricula)
                .IsUnique();

            modelBuilder.Entity<Professor>()
                .HasIndex(p => p.Matricula)
                .IsUnique();

            // Turma 1 : N Alunos
            modelBuilder.Entity<Aluno>()
                .HasOne(a => a.Turma)
                .WithMany(t => t.Alunos)
                .HasForeignKey(a => a.TurmaId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProfessorTurma: chave primária composta
            modelBuilder.Entity<ProfessorTurma>()
                .HasKey(pt => new { pt.ProfessorId, pt.TurmaId });

            // Professor N : N Turma, através de ProfessorTurma
            modelBuilder.Entity<ProfessorTurma>()
                .HasOne(pt => pt.Professor)
                .WithMany(p => p.ProfessorTurmas)
                .HasForeignKey(pt => pt.ProfessorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProfessorTurma>()
                .HasOne(pt => pt.Turma)
                .WithMany(t => t.ProfessorTurmas)
                .HasForeignKey(pt => pt.TurmaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
