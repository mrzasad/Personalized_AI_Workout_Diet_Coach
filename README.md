# Personalized AI Workout & Diet Coach

A lightweight .NET 8 Web API that provides two AI-powered chat endpoints:

- /api/workout/chat — personalized workout coaching
- /api/diet/chat — personalized diet & nutrition coaching

The API uses Azure OpenAI via the Azure.AI.OpenAI SDK and a small wrapper OpenAiChatService to send a system prompt + user message and return the assistant response.

## Quick overview

- Language / framework: .NET 8 (ASP.NET Core)
- AI integration: Azure OpenAI (Azure.AI.OpenAI)
- Endpoints documented via Swagger in development environment

## Available endpoints

1) Workout chat
- POST /api/workout/chat
- Body: { "message": "Your message to the workout coach" }
- Returns: { "response": "AI generated text" }

2) Diet chat
- POST /api/diet/chat
- Body: { "message": "Your message to the diet coach" }
- Returns: { "response": "AI generated text" }

Examples (curl)

- Workout:
  curl -X POST https://localhost:5001/api/workout/chat \
    -H "Content-Type: application/json" \
    -d '{"message":"I want to build muscle, I have 3 days per week, what routine should I follow?"}'

- Diet:
  curl -X POST https://localhost:5001/api/diet/chat \
    -H "Content-Type: application/json" \
    -d '{"message":"I am vegetarian and want to lose 10 lbs in 3 months, suggestions?"}'

## Configuration

The project reads Azure OpenAI configuration from appsettings.json (or appsettings.Development.json):

AzureOpenAI:
- Endpoint: Your Azure OpenAI endpoint (for example: https://your-resource.openai.azure.com)
- ApiKey: Your Azure OpenAI API key
- Deployment: The deployment name (model deployment) you created in Azure

Example (appsettings.json):

{
  "AzureOpenAI": {
    "Endpoint": "https://your-resource.openai.azure.com",
    "ApiKey": "YOUR_KEY",
    "Deployment": "gpt-4-deployment"
  }
}

## Running locally

1. Restore & build
   dotnet restore
   dotnet build

2. Run
   dotnet run

3. Open Swagger (development only)
   https://localhost:<port>/swagger
