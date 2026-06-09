using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace aula_API_2.models
{
    public class Carro
    {
        public int Id { get; set; }
        public string Marca { get; set; } = string.Empty;
        public int Ano { get; set; }
        public string Modelo { get; internal set; } = string.Empty;
    }
}