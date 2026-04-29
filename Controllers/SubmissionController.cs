using Microsoft.AspNetCore.Mvc;
using CodingPlatformAPI.Data;
using CodingPlatformAPI.Models;
using CodingPlatformAPI.Services;

namespace CodingPlatformAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubmissionController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CodeExecutionService _executor;

        public SubmissionController(AppDbContext context, CodeExecutionService executor)
        {
            _context = context;
            _executor = executor;
        }

        // 🔥 RUN API (Sample Test Cases)
        [HttpPost("run")]
        public IActionResult Run(Submission submission)
        {
            var testCases = _context.TestCases
                .Where(t => t.ProblemId == submission.ProblemId && t.IsSample)
                .ToList();

            if (!testCases.Any())
                return BadRequest("No sample test cases found");

            var results = new List<object>();

            foreach (var test in testCases)
            {
                var output = _executor.ExecuteCode(
                    submission.Code,
                    submission.Language,
                    test.Input
                );

                results.Add(new
                {
                    Input = test.Input,
                    Expected = test.ExpectedOutput,
                    Output = output,
                    Passed = output.Trim() == test.ExpectedOutput?.Trim()
                });
            }

            return Ok(results);
        }

        // 🔥 SUBMIT API (All Test Cases)
        [HttpPost("submit")]
        public IActionResult Submit(Submission submission)
        {
            var problem = _context.Problems.Find(submission.ProblemId);

            if (problem == null)
                return NotFound("Problem not found");

            var testCases = _context.TestCases
                .Where(t => t.ProblemId == submission.ProblemId)
                .ToList();

            if (!testCases.Any())
                return BadRequest("No test cases found");

            int passed = 0;

            foreach (var test in testCases)
            {
                var output = _executor.ExecuteCode(
                    submission.Code,
                    submission.Language,
                    test.Input
                );

                if (output.Trim() == test.ExpectedOutput?.Trim())
                    passed++;
            }

            submission.Result = passed == testCases.Count
                ? "Accepted"
                : $"{passed}/{testCases.Count} Failed";

            _context.Submissions.Add(submission);
            _context.SaveChanges();

            return Ok(submission);
        }

        // ✅ Get all submissions
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Submissions.ToList());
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