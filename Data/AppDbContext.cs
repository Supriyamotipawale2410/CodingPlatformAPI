using Microsoft.EntityFrameworkCore;
using CodingPlatformAPI.Models;

namespace CodingPlatformAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Problem> Problems { get; set; }
    public DbSet<Submission> Submissions { get; set; }
    public DbSet<TestCase> TestCases { get; set; }}