using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class FilesController : ControllerBase
{
    private readonly string _path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

    public FilesController()
    {
        if (!Directory.Exists(_path)) Directory.CreateDirectory(_path);
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var filePath = Path.Combine(_path, file.FileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        return Ok();
    }

    [HttpGet("list")]
    public IActionResult ListFiles()
    {
        var files = Directory.GetFiles(_path).Select(Path.GetFileName);
        return Ok(files);
    }
}