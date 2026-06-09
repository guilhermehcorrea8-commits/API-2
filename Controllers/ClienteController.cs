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
    public class ClienteController : ControllerBase
    {
        private static List<Cliente> clientes = new()
        {
            new Cliente
            {
                Id = 1,
                Nome = "João",
                Email = "joao@gmail.com",
                Idade = 20
            }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var cliente = clientes.FirstOrDefault(x => x.Id == id);

            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        [HttpPost]
        public IActionResult Adicionar(Cliente cliente)
        {
            clientes.Add(cliente);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = cliente.Id },
                cliente
            );
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Cliente novo)
        {
            var cliente = clientes.FirstOrDefault(x => x.Id == id);

            if (cliente == null)
                return NotFound();

            cliente.Nome = novo.Nome;
            cliente.Email = novo.Email;
            cliente.Idade = novo.Idade;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            var cliente = clientes.FirstOrDefault(x => x.Id == id);

            if (cliente == null)
                return NotFound();

            clientes.Remove(cliente);

            return NoContent();
        }
    }
}