namespace CodingPlatformAPI.Models;

public class Submission
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProblemId { get; set; }

    public string? SubmittedOutput { get; set; }
    public string? Result { get; set; }
}