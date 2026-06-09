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
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new()
        {
            new Produto
            {
                Id = 1,
                Nome = "Notebook",
                Preco = 3500,
                Estoque = 10
            },

            new Produto
            {
                Id = 2,
                Nome = "Mouse",
                Preco = 80,
                Estoque = 50
            },

            new Produto
            {
                Id = 3,
                Nome = "Teclado",
                Preco = 150,
                Estoque = 20
            }
        };

        [HttpGet]
        public IActionResult GetTodos()
        {
            return Ok(produtos);
        }


        [HttpGet("{id}")]
        public IActionResult GetPorId(int id)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado");

            return Ok(produto);
        }


        [HttpGet("maior100")]
        public IActionResult Maior100()
        {
            var lista = produtos.Where(x => x.Preco > 100);

            return Ok(lista);
        }


        [HttpGet("buscar")]
        public IActionResult Buscar(string nome)
        {
            var resultado = produtos.Where(x =>
                x.Nome.Contains(nome,
                StringComparison.OrdinalIgnoreCase));

            return Ok(resultado);
        }


        [HttpPost]
        public IActionResult Adicionar(Produto produto)
        {
            if (string.IsNullOrEmpty(produto.Nome))
                return BadRequest("Nome obrigatório");

            produtos.Add(produto);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = produto.Id },
                produto
            );
        }


        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Produto novo)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
                return NotFound();

            produto.Nome = novo.Nome;
            produto.Preco = novo.Preco;
            produto.Estoque = novo.Estoque;

            return NoContent();
        }


        [HttpPut("{id}/nome")]
        public IActionResult AlterarNome(int id, string nome)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
                return NotFound();

            produto.Nome = nome;

            return NoContent();
        }


        [HttpPut("{id}/preco")]
        public IActionResult AlterarPreco(int id, decimal preco)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
                return NotFound();

            produto.Preco = preco;

            return NoContent();
        }



        [HttpPut("{id}/estoque")]
        public IActionResult AlterarEstoque(int id, int estoque)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
                return NotFound();

            produto.Estoque = estoque;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            var produto = produtos.FirstOrDefault(x => x.Id == id);

            if (produto == null)
                return NotFound();

            produtos.Remove(produto);

            return NoContent();
        }

        [HttpDelete]
        public IActionResult Limpar()
        {
            produtos.Clear();

            return NoContent();
        }
    }
}