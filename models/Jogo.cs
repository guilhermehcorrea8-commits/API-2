using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_API_2.models
{
    public class Jogo
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Plataforma { get; set; } = string.Empty;
        public decimal Preco { get; set; }
    }
}