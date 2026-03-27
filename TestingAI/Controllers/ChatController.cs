using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/chat")]
public class ChatController : ControllerBase
{
    private readonly LlmService _llm;

    public ChatController(LlmService llm)
    {
        _llm = llm;
    }

    public record ChatRequest(string Prompt);

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
            return BadRequest("Prompt required");

        var response = await _llm.GenerateAsync(request.Prompt);

        return Ok(new { response });
    }
}