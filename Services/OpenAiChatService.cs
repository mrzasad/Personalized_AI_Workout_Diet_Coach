using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;

namespace Personalized_AI_Workout_Diet_Coach.Services
{
	public class OpenAiChatService
	{
		private readonly ChatClient _chat;

		public OpenAiChatService(IConfiguration config)
		{
			var endpoint = new Uri(config["AzureOpenAI:Endpoint"]!);
			var key = new AzureKeyCredential(config["AzureOpenAI:ApiKey"]!);
			var deployment = config["AzureOpenAI:Deployment"]!;

			var client = new AzureOpenAIClient(endpoint, key);
			_chat = client.GetChatClient(deployment);
		}

		public async Task<string> GetResponseAsync(string systemPrompt, string userMessage)
		{
			var messages = new List<ChatMessage>
		{
			new SystemChatMessage(systemPrompt),
			new UserChatMessage(userMessage)
		};

			var response = await _chat.CompleteChatAsync(messages, new ChatCompletionOptions
			{
				Temperature = 0.7f
			});

			return string.Concat(response.Value.Content.Select(c => c.Text));
		}
	}
}
