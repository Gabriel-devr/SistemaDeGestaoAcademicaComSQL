using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaDeGestaoAcademica.Models
{
    internal abstract class Funcionario
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Formação { get; set; }
        public string CPF { get; set; }
        public DateTime DataDeAdmissão { get; set; }
        public DateTime DataDeDemissão { get; set; }
        public DateTime DataDeNascimento { get; set; }
        public decimal Salario { get; set; }
    }
}
