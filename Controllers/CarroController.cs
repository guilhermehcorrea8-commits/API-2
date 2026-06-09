using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aula_API_2.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{

    [ApiController]
    [Route("carro")]
    public class CarroController : ControllerBase
    {
        private static List<Carro> carros = new List<Carro>()
        {
            new Carro {Id = 1, Marca = "Volkswagen", Modelo = "Fusca", Ano = 1970},
            new Carro {Id = 2, Marca = "Honda", Modelo = "Civic", Ano = 2020},
            new Carro {Id = 3, Marca = "Chevrolet", Modelo = "Onix", Ano = 2018},
        };
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(carros);
        }
    }
}