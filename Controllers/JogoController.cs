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
    public class JogoController : ControllerBase
    {
        private static List<Jogo> jogos = new()
        {
            new Jogo
            {
                Id = 1,
                Nome = "Minecraft",
                Plataforma = "PC",
                Preco = 150
            },
            new Jogo
            {
                Id = 2,
                Nome = "FIFA",
                Plataforma = "PS5",
                Preco = 300
            }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(jogos);
        }

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
                return NotFound();

            return Ok(jogo);
        }

        [HttpPost]
        public IActionResult Adicionar(Jogo jogo)
        {
            jogos.Add(jogo);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = jogo.Id },
                jogo
            );
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Jogo novo)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
                return NotFound();

            jogo.Nome = novo.Nome;
            jogo.Plataforma = novo.Plataforma;
            jogo.Preco = novo.Preco;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);

            if (jogo == null)
                return NotFound();

            jogos.Remove(jogo);

            return NoContent();
        }
    }
}