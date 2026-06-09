using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{
    [ApiController]
    [Route("filme")]
    public class FilmeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Vingadores, Matrix, Interestelar");
        }
    }
}