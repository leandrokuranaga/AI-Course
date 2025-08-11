using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

var builder = Kernel.CreateBuilder();
builder.AddOllamaChatCompletion("llama3.2:latest", new Uri("http://localhost:11434"));

var kernel = builder.Build();
var chat = kernel.GetRequiredService<IChatCompletionService>();

var history = new ChatHistory();
history.AddSystemMessage("Why do we have to use prepositions in English?");

while (true)
{
    Console.Write("You: ");
    var userInput = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(userInput))
    {
        Console.WriteLine("Exiting...");
        break;
    }

    history.AddUserMessage(userInput);
    
    var response = await chat.GetChatMessageContentsAsync(history);
    Console.WriteLine("AI: " + response.First().Content);
    
    var message = response.First();

    history.AddMessage(message.Role, message.Content ?? string.Empty);
}