using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioControllerSlidesEx : ControllerBase
    {
        [HttpGet("obterDataHoraAtual")]
        public IActionResult ObterDataHora()
        {
            var obj = new
            {
                data = DateTime.Now.ToLongDateString(),
                hora = DateTime.Now.ToShortTimeString(),
            };
            return Ok(obj);
        }
    }
}