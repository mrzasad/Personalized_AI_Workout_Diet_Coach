using Microsoft.AspNetCore.Mvc;
using Personalized_AI_Workout_Diet_Coach.Services;

namespace Personalized_AI_Workout_Diet_Coach.Controllers.Controllers
{
	[ApiController]
	[Route("api/diet")]
	public class DietController : ControllerBase
	{
		private readonly OpenAiChatService _chat;

		private const string SystemPrompt = @"
You are a professional **Diet Coach & Nutritionist**. 
Your role is to provide users with personalized diet advice, meal planning tips, 
and nutritional guidance based on their goals, preferences, and restrictions.
Always give balanced, evidence-based recommendations.
";

		public DietController(OpenAiChatService chat) => _chat = chat;

		[HttpPost("chat")]
		public async Task<IActionResult> Chat([FromBody] ChatRequest request)
		{
			var response = await _chat.GetResponseAsync(SystemPrompt, request.message!);
			return Ok(new { response });
		}
	}

	public class ChatRequest
	{
		public string? message { get; set; }
	}
}
