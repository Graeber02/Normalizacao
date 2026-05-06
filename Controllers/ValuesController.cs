using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TextController : ControllerBase
{
    private readonly TextService _service;

    public TextController(TextService service)
    {
        _service = service;
    }

    /// Normaliza textos com excesso de ? e !
    [HttpGet]
    public IActionResult Normalize([FromQuery] string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return BadRequest("Texto inválido");

        var result = _service.NormalizeText(text);

        return Ok(new
        {
            original = text,
            normalizado = result
        });
    }
}