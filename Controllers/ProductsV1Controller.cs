using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ScalarApiExample.Controllers;

[ApiController]
[ApiVersion("1.0")] // Specifies this is version 1.0
[Route("api/v1/[controller]")]
[Route("api/v3/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
[Route("api/v{apiVersion}/[controller]")]
public class ProductsV1Controller : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var version = HttpContext.GetRequestedApiVersion();
        return Ok(new { Version = "version", ProductName = "Generic Product", Price = 9.99m });
    }
}