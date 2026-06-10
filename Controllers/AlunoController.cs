using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aula_API_2.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{
   [ApiController]
    [Route("aluno")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>()
        {
            new Aluno {Id = 1,Nota = 5, Nome = "João", Idade = 20},
            new Aluno {Id = 2,Nota = 7, Nome = "Maria", Idade = 22},
            new Aluno {Id = 3,Nota = 6, Nome = "Pedro", Idade = 19},
        };
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(alunos);
        }
        [HttpPost]
        public IActionResult post(Aluno aluno)
        {
            alunos.Add(aluno);
            return Ok(aluno);
        }
    }
}