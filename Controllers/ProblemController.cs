using Microsoft.AspNetCore.Mvc;
using CodingPlatformAPI.Data;
using CodingPlatformAPI.Models;

namespace CodingPlatformAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProblemController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProblemController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Problems.ToList());
        }

        [HttpPost]
        public IActionResult Add(Problem problem)
        {
            _context.Problems.Add(problem);
            _context.SaveChanges();
            return Ok(problem);
        }
    }
}