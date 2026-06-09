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
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new()
        {
            new Carro{Id=1,Marca="Volkswagen",Modelo="Gol",Ano=2020},
            new Carro{Id=2,Marca="Honda",Modelo="Civic",Ano=2022}
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(carros);
        }

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
                return NotFound();

            return Ok(carro);
        }

        [HttpPost]
        public IActionResult Adicionar(Carro carro)
        {
            carros.Add(carro);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = carro.Id },
                carro
            );
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Carro novo)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
                return NotFound();

            carro.Marca = novo.Marca;
            carro.Modelo = novo.Modelo;
            carro.Ano = novo.Ano;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            var carro = carros.FirstOrDefault(c => c.Id == id);

            if (carro == null)
                return NotFound();

            carros.Remove(carro);

            return NoContent();
        }
    }
}