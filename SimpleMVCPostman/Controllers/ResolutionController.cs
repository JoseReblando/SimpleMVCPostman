using Microsoft.AspNetCore.Mvc;
using SimpleMVCPostman.Models;

namespace SimpleMVCPostman.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResolutionController : ControllerBase
    {
        private static List<Resolution> resolutions = new List<Resolution>()
        {
            new Resolution { Id = 1, Title = "Learn MVC" },
            new Resolution { Id = 2, Title = "Use Postman" }
        };

        // GET: api/resolution
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(resolutions); // 200
        }

        // POST: api/resolution
        [HttpPost]
        public IActionResult Create(Resolution resolution)
        {
            if (resolution == null)
                return BadRequest(); // 400

            resolution.Id = resolutions.Count + 1;
            resolutions.Add(resolution);

            return Created("", resolution); // 201
        }
    }
}
