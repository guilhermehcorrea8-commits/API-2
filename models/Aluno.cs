using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_API_2.models
{
    public class Aluno
    {
        public int Id { get; set; }
        public int Nota { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
    }
}