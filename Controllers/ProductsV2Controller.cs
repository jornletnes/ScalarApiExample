using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ScalarApiExample.Controllers;

[ApiController]
[ApiVersion("2.0")] // Specifies this is version 2.0
[ApiVersion(4)]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsV2Controller : ControllerBase
{
    // [HttpGet]
    [MapToApiVersion(2)]
    public IActionResult Get()
    {
        // V2 includes a new 'Description' field
        var version = HttpContext.GetRequestedApiVersion();

        return Ok(new { Version = version, ProductName = "Premium Product", Price = 19.99m, Description = "A high-quality product." });
    }
    
    [HttpGet]
    [MapToApiVersion(4)]
    public IActionResult GetV4()
    {
        // V2 includes a new 'Description' field
        var version = HttpContext.GetRequestedApiVersion();

        return Ok(new { Version = version, ProductName = "I am number four", Price = 4m, Description = "I am 4" });
    }
}