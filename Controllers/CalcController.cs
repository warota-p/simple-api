using Microsoft.AspNetCore.Mvc;

namespace simple_api.Controllers;

[ApiController]
[Route("calc")]
public class CalcController : ControllerBase
{
    [HttpGet("add")]
    public IActionResult Add([FromQuery] double a, [FromQuery] double b)
    {
        return Ok(new { operation = "add", a, b, result = a + b });
    }

    [HttpGet("subtract")]
    public IActionResult Subtract([FromQuery] double a, [FromQuery] double b)
    {
        return Ok(new { operation = "subtract", a, b, result = a - b });
    }

    [HttpGet("multiple")]
    public IActionResult Multiple([FromQuery] double a, [FromQuery] double b)
    {
        return Ok(new { operation = "multiple", a, b, result = a * b });
    }

    [HttpGet("divide")]
    public IActionResult Divide([FromQuery] double a, [FromQuery] double b)
    {
        if (b == 0)
        {
            return BadRequest(new { error = "Cannot divide by zero" });
        }
        return Ok(new { operation = "divide", a, b, result = a / b });
    }
}
