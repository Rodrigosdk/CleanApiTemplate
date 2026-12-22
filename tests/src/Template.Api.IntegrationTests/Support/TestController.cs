using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Template.Communication.Requests;
using Template.Exception;
using Template.Exception.Exception;

namespace Template.Api.IntegrationTests.Support;

// Endpoints que existem só nos testes, para exercitar o pipeline de erros e de localização
// sem depender dos recursos de negócio do projeto
[ApiController]
[Route("api/test")]
[SuppressMessage("Performance", "CA1822", Justification = "Ações de controller não podem ser estáticas")]
public class TestController : ControllerBase
{
    public const string ThrowUri = "/api/test/error";
    public const string ValidationUri = "/api/test/validation";
    public const string BodyUri = "/api/test/body";

    [HttpGet("error")]
    public IActionResult Throw([FromServices] ExceptionToThrow exceptionToThrow) => throw exceptionToThrow.Exception;

    [HttpGet("validation")]
    public IActionResult Validation() => throw new ErrorOnValidationException(
    [
        ResourcesMessageException.INVALID_EMAIL,
        string.Format(CultureInfo.CurrentCulture, ResourcesMessageException.INVALID_PAGE_SIZE, RequestPaginationJson.MaxPageSize)
    ]);

    [HttpPost("body")]
    public IActionResult Body([FromBody] TestBody body) => Ok(body);
}

public sealed class ExceptionToThrow(System.Exception exception)
{
    public System.Exception Exception { get; } = exception;
}

public sealed class TestBody
{
    public int Quantidade { get; set; }
}
