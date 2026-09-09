namespace JobTracker.Api.Models;

public record Job(
    string Id,
    string Title,
    string Employer,
    string? Location
);