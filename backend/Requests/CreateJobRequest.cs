namespace JobTracker.Api.Requests;

public record CreateJobRequest(
    string Title,
    string Employer,
    string? Location
);