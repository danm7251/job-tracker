namespace JobTracker.Api.Models;

public class Job {
    public int Id { get; set; }
    public string Title { get; set; }
    public string Employer { get; set; }
    public string? Location { get; set; }
}