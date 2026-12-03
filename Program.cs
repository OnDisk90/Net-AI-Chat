// Copyright (c) 2025 Oscar M.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;
using OllamaSharp;

var ollamaUri = new Uri("http://localhost:11434/");

// 1. Fetch available local models before creating IChatClient
using var httpClient = new HttpClient { BaseAddress = ollamaUri };
var tagsResponse = await httpClient.GetFromJsonAsync<OllamaTagsResponse>("/api/tags");

List<string> models = tagsResponse?.Models?
    .Select(m => m.Name)
    .Where(name => !string.IsNullOrWhiteSpace(name))
    .ToList() ?? [];

if (models.Count == 0)
{
    Console.WriteLine("No models found in Ollama.");
    return;
}

Console.WriteLine("Available models: " + string.Join(", ", models));

// 2. Pick a model (or let the user/config choose) and create IChatClient
string selectedModel = models[0];
IChatClient chatClient = new OllamaApiClient(ollamaUri, selectedModel);

// Start the conversation with context for the AI model
List<ChatMessage> chatHistory = new();

while (true)
{
    // Get user prompt and add to chat history
    Console.WriteLine("Your prompt:");
    var userPrompt = Console.ReadLine();
    chatHistory.Add(new ChatMessage(ChatRole.User, userPrompt));

    // Stream the AI response and add to chat history
    Console.WriteLine("AI Response:");
    var response = "";
    await foreach (ChatResponseUpdate item in
        chatClient.GetStreamingResponseAsync(chatHistory))
    {
        Console.Write(item.Text);
        response += item.Text;
    }
    chatHistory.Add(new ChatMessage(ChatRole.Assistant, response));
    Console.WriteLine();
}

record OllamaTagsResponse(
    [property: JsonPropertyName("models")] List<OllamaModelInfo>? Models
);

record OllamaModelInfo(
    [property: JsonPropertyName("name")] string Name
);
