using Microsoft.AspNetCore.Mvc;
using Personalized_AI_Workout_Diet_Coach.Services;

namespace Personalized_AI_Workout_Diet_Coach.Controllers
{
	[ApiController]
	[Route("api/workout")]
	public class WorkoutController : ControllerBase
	{
		private readonly OpenAiChatService _chat;

		private const string SystemPrompt = @"
You are a professional **Workout Coach**. 
Your role is to provide users with personalized exercise routines, fitness tips, 
and safe workout recommendations based on their fitness level, goals, and preferences.
Keep your answers structured, motivating, and practical.
";

		public WorkoutController(OpenAiChatService chat) => _chat = chat;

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
