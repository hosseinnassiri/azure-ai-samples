using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;

IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string endpoint = config["AZURE_OPENAI_ENDPOINT"] ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT is not set in user secrets.");
string deployment = config["AZURE_OPENAI_GPT_NAME"] ?? throw new InvalidOperationException("AZURE_OPENAI_GPT_NAME is not set in user secrets.");

IChatClient chatClient =
    new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
    .GetChatClient(deployment)
    .AsIChatClient();

// Path to the local file to summarize
string filePath = "samples.txt"; // Change to your file path
if (!File.Exists(filePath))
{
    Console.WriteLine($"File not found: {filePath}");
    return;
}

string fileContent = File.ReadAllText(filePath);

// Prepare the prompt for summarization
string prompt = $"Summarize the following file content:\n{fileContent}";

List<ChatMessage> chatHistory = [new ChatMessage(ChatRole.User, prompt)];

Console.WriteLine("Summary:\n");
string summary = "";
await foreach (ChatResponseUpdate item in chatClient.GetStreamingResponseAsync(chatHistory))
{
    Console.Write(item.Text);
    summary += item.Text;
}
