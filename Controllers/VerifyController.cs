using Microsoft.AspNetCore.Mvc;
using SecureDoorAccessControl.Services;

namespace SecureDoorAccessControl.Controllers;

[ApiController]
[Route("api/verify")]
public class VerifyController(DocumentReader service) : ControllerBase
{
    private const string UseCase = "secure-door-access-control";

    [HttpPost]
    public async Task<IActionResult> Post([FromForm] IFormFile image)
    {
        if (image is null || image.Length == 0)
            return BadRequest(new { error = "image is required" });

        using var stream = new MemoryStream();
        await image.CopyToAsync(stream);

        try
        {
            var result = await service.VerifyAsync(stream.ToArray(), UseCase);
            return Ok(result);
        }
        catch (NotImplementedException ex)
        {
            return StatusCode(501, new { error = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(503, new { error = "SDK service unreachable: " + ex.Message });
        }
    }
}
