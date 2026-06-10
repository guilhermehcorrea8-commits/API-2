using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aula_API_2.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{
    [ApiController]
    [Route("time")]
    public class TimeController : ControllerBase
    {
        public static List<Time> times = new List<Time>()
        {
            new Time { Nome = "Grêmio" },
            new Time { Nome = "Internacional" },
            new Time { Nome = "Juventude" }
        };
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(times);
        }
        [HttpPost]
        public IActionResult Post(Time time)
        {
            times.Add(time);
            return Ok(time);
        }
    }
}