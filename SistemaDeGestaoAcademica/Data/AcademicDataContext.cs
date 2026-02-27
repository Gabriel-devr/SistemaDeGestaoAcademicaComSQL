using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using System.Collections.Generic;
using System.Text;
using SistemaDeGestaoAcademica.Models;

namespace SistemaDeGestaoAcademica.Data
{
    internal class AcademicDataContext :DbContext
    {
        public DbSet<Aluno> Alunos { get; set; } 
        public DbSet<Diretor> Diretores { get; set; }
        public DbSet<Disciplina> Disciplinas { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Nota> Notas { get; set; }
        public DbSet<Professor> Professores { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(STRING CONNECTION);
        }
    }
}
