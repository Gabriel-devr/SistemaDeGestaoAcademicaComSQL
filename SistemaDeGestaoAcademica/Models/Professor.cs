using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaDeGestaoAcademica.Models
{
    internal class Professor : Funcionario
    {
        public int CNP { get; set; }
        public int DisciplinasId { get; set; }
        public IList<Disciplina> Disciplinas { get; set; };
    }
}
