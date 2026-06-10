using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{
    [ApiController]
    [Route("mensagem")]
    public class MensagemController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Bem-vindo à API .NET 8.");
        }
        [HttpPost]
        public IActionResult Post([FromBody]string mensagem)
        {
            return Ok(mensagem);
        }
    }
}