using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aula_API_2.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new()
        {
            new Livro{Id=1,Titulo="Clean Code",Autor="Robert Martin",Ano=2008},
            new Livro{Id=2,Titulo="O Hobbit",Autor="Tolkien",Ano=1937}
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(livros);
        }

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
                return NotFound();

            return Ok(livro);
        }

        [HttpPost]
        public IActionResult Adicionar(Livro livro)
        {
            livros.Add(livro);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = livro.Id },
                livro
            );
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Livro novo)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
                return NotFound();

            livro.Titulo = novo.Titulo;
            livro.Autor = novo.Autor;
            livro.Ano = novo.Ano;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
                return NotFound();

            livros.Remove(livro);

            return NoContent();
        }
    }
}