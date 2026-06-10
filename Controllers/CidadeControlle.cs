using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{
    [ApiController]
    [Route("cidade")]
    public class CidadeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Caxias do Sul");
        }
           [HttpPost]
        public IActionResult Post([FromBody]string cidade)
        {
            return Ok(cidade);
        }
    }
}