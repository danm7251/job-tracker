using JobTracker.Api.Requests;

namespace JobTracker.Api.Endpoints;

public class Endpoints {
    public static IResult AddJob(CreateJobRequest request) {
        return Results.Ok(request);
    }

    public static IResult DeleteJob(int id) {
        return Results.Ok(id);
    }
}