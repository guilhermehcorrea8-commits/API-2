using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace aula_API_2.Controllers
{

    [ApiController]
    [Route("status")]
    public class StatusController : ControllerBase
    {
        private static readonly List<string> _statuses = new List<string>();

        [HttpGet]
        public IActionResult Get()
        {
            if (_statuses.Count == 0)
            {
                return Ok("API Online");
            }
            return Ok(_statuses);
        }

        [HttpPost]
        public IActionResult Post([FromBody] string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return BadRequest("Status cannot be empty.");
            }

            _statuses.Add(status);
            return Ok(status);
        }
    }
}