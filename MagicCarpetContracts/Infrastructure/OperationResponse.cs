using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MagicCarpetContracts.Infrastructure;

public class OperationResponse
{
    public HttpStatusCode StatusCode { get; set; }

    public object? Result { get; set; }

    public IActionResult GetResponse(HttpRequest request, HttpResponse response)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(response);

        response.StatusCode = (int)StatusCode;

        if (Result is null)
        {
            return new StatusCodeResult((int)StatusCode);
        }

        return new ObjectResult(Result);
    }

    protected static TResult OK<TResult, TData>(TData data) where TResult : OperationResponse,
        new() => new() { StatusCode = HttpStatusCode.OK, Result = data };

    protected static TResult NoContent<TResult>() where TResult : OperationResponse,
        new() => new() { StatusCode = HttpStatusCode.NoContent };

    protected static TResult BadRequest<TResult>(string? errorMessage = null) where TResult : OperationResponse,
        new() => new() { StatusCode = HttpStatusCode.BadRequest, Result = errorMessage };

    protected static TResult NotFound<TResult>(string? errorMessage = null) where TResult : OperationResponse,
        new() => new() { StatusCode = HttpStatusCode.NotFound, Result = errorMessage };

    protected static TResult InternalServerError<TResult>(string? errorMessage = null) where TResult : OperationResponse,
        new() => new() { StatusCode = HttpStatusCode.InternalServerError, Result = errorMessage };
}
