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
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            return Ok(produto);
        }

        [HttpGet("maior100")]
        public IActionResult GetProdutosMaior100()
        {
            var resultado = produtos
                .Where(p => p.Preco > 100)
                .ToList();

            return Ok(resultado);
        }

        [HttpGet("buscar")]
        public IActionResult BuscarPorNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return BadRequest("Informe um nome para pesquisa.");

            var resultado = produtos
                .Where(p => p.Nome.Contains(
                    nome,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(resultado);
        }


        [HttpPost]
        public IActionResult Adicionar([FromBody] Produto produto)
        {
            if (string.IsNullOrWhiteSpace(produto.Nome))
                return BadRequest("Nome é obrigatório.");

            if (produto.Preco <= 0)
                return BadRequest("Preço deve ser maior que zero.");

            if (produtos.Any(p => p.Id == produto.Id))
                return BadRequest("Já existe um produto com este Id.");

            produtos.Add(produto);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = produto.Id },
                produto
            );
        }


        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, Produto novoProduto)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produto.Nome = novoProduto.Nome;
            produto.Preco = novoProduto.Preco;
            produto.Estoque = novoProduto.Estoque;

            return NoContent();
        }

        [HttpPut("{id}/nome")]
        public IActionResult AlterarNome(
            int id,
            [FromQuery] string nome)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            if (string.IsNullOrWhiteSpace(nome))
                return BadRequest("Nome inválido.");

            produto.Nome = nome;

            return NoContent();
        }

        [HttpPut("{id}/preco")]
        public IActionResult AlterarPreco(
            int id,
            [FromQuery] decimal preco)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            if (preco <= 0)
                return BadRequest("Preço inválido.");

            produto.Preco = (double)preco;

            return NoContent();
        }

        [HttpPut("{id}/estoque")]
        public IActionResult AlterarEstoque(
            int id,
            [FromQuery] int estoque)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            if (estoque < 0)
                return BadRequest("Estoque inválido.");

            produto.Estoque = estoque;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Excluir(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            produtos.Remove(produto);

            return NoContent();
        }

        [HttpDelete]
        public IActionResult Limpar()
        {
            if (!produtos.Any())
                return NotFound("A lista já está vazia.");

            produtos.Clear();

            return NoContent();
        }
    }
}