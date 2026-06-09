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
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new()
        {
            new Filme{Id=1,Nome="Matrix",Genero="Ação",Ano=1999},
            new Filme{Id=2,Nome="Vingadores",Genero="Herói",Ano=2019}
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(filmes);
        }

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
                return NotFound();

            return Ok(filme);
        }

        [HttpPost]
        public IActionResult Adicionar(Filme filme)
        {
            filmes.Add(filme);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = filme.Id },
                filme
            );
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Filme novo)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
                return NotFound();

            filme.Nome = novo.Nome;
            filme.Genero = novo.Genero;
            filme.Ano = novo.Ano;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            var filme = filmes.FirstOrDefault(f => f.Id == id);

            if (filme == null)
                return NotFound();

            filmes.Remove(filme);

            return NoContent();
        }
    }
}