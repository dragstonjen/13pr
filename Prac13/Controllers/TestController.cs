using Microsoft.AspNetCore.Mvc;

namespace Prac13.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("error-middleware")]
    public IActionResult GetMiddlewareError() => throw new Exception("Помилка для Middleware!");

    [ServiceFilter(typeof(CustomExceptionFilter))]
    [HttpGet("error-filter")]
    public IActionResult GetFilterError() => throw new Exception("Помилка для Фільтра!");
}