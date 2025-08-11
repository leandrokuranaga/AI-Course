using OpenAI.Chat;

ChatClient client = new(model: "gpt-4o-mini", 
    apiKey: "<YOU_API_KEY>");

string prompt = "Why do we have to use prepositions in English?";

await foreach (var msg in client.CompleteChatStreamingAsync(prompt))
{
    foreach (var item in msg.ContentUpdate)
    {
        Console.Write(item.Text);
    }
}