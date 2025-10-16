using Microsoft.AspNetCore.Mvc;

namespace MyWrapper.Shared;
public class ApiProblemDetails : ProblemDetails
{
    public string? Code { get; set; }
    public string? CorrelationId { get; set; }
}
