using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaDeGestaoAcademica.Models
{
    internal class Disciplina
    {
        public int Id { get; set; }
        public int NotaId { get; set; }
        public Nota Nota { get; set; }
        public int AlunoId { get; set; }
        public Aluno Aluno { get; set; }
        public int MateriaId { get; set; }
        public EMateria Materia { get; set; }
    }
}
