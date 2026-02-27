using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaDeGestaoAcademica.Models
{
    internal class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public Guid Matricula { get; set; } = Guid.NewGuid();
        public DateTime DataDeNascimento { get; set; }
        public int DisciplinaId { get; set; }
        public IList<Disciplina> Disciplinas { get; set; }
        public int NotasId { get; set; }
        public IList<Nota> Notas { get; set; }
        
    }
}
