using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaDeGestaoAcademica.Models
{
    internal class Nota
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public Aluno Aluno { get; set; }
        public int DisciplinaId { get; set; }
        public Disciplina Disciplina { get; set; }
        public double Valor { get; set; }
    }
}
