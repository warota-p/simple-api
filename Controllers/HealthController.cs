using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace simple_api.Controllers;

[ApiController]
[Route("health")]
[AllowAnonymous]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new 
        { 
            status = "Healthy", 
            timestamp = DateTime.UtcNow,
            service = "SimpleAPI"
        });
    }
}
