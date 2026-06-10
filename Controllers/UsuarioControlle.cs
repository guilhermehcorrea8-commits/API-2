using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{
    [ApiController]
    [Route("usuario")]
    public class UsuarioController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var usuario = new
            {
                nome = "Thiago",
                idade = 30
            };

            return Ok(usuario);
        }
        [HttpPost]
        public IActionResult Post([FromBody]dynamic usuario)
        {
            return Ok(usuario);
        }
    }
}