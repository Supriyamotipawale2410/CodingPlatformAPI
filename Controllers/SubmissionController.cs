using Microsoft.AspNetCore.Mvc;
using CodingPlatformAPI.Data;
using CodingPlatformAPI.Models;

namespace CodingPlatformAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubmissionController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Submit solution
        [HttpPost]
        public IActionResult Submit(Submission submission)
        {
            var problem = _context.Problems.Find(submission.ProblemId);

            if (problem == null)
                return NotFound("Problem not found");

            // 🔥 Core Logic (evaluation)
            var testCases = _context.TestCases
                        .Where(t => t.ProblemId == submission.ProblemId)
                        .ToList();

if (!testCases.Any())
    return BadRequest("No test cases found");

int passed = 0;

foreach (var test in testCases)
{
    if (submission.SubmittedOutput?.Trim().ToLower() ==
        test.ExpectedOutput?.Trim().ToLower())
    {
        passed++;
    }
}

submission.Result = $"{passed}/{testCases.Count} Test Cases Passed";

            _context.Submissions.Add(submission);
            _context.SaveChanges();

            return Ok(submission);
        }

        // ✅ Get all submissions
        [HttpGet]
        public IActionResult GetAll()
        {
            var submissions = _context.Submissions.ToList();
            return Ok(submissions);
        }

        // ✅ Get submissions by user
        [HttpGet("user/{userId}")]
        public IActionResult GetByUser(int userId)
        {
            var data = _context.Submissions
                               .Where(s => s.UserId == userId)
                               .ToList();

            return Ok(data);
        }
    }
}