// See https://aka.ms/new-console-template for more information
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.ComponentModel;

Console.WriteLine("-- Story writer agent ----");


//OpenAI
//Azure OpenAI
//Foundry Local
//Ollama
//GitHub Models
//Many others

IChatClient chatClient =
    new ChatClient(
            "llama3.2",
            new ApiKeyCredential("noapikey"),
            new OpenAIClientOptions { Endpoint = new Uri("http://localhost:11434/v1") })
        .AsIChatClient();

AIAgent writer = new ChatClientAgent(
    chatClient,
    new ChatClientAgentOptions
    {
        Name = "Writer",
        Instructions = "Write stories that are engaging and creative.",
        ChatOptions = new ChatOptions
        {
           Tools = [ AIFunctionFactory.Create(GetAuthor),
                AIFunctionFactory.Create(FormatStory)]
        }
    });

// Create a specialized editor agent
AIAgent editor = new ChatClientAgent(
    chatClient,
    new ChatClientAgentOptions
    {
        Name = "Editor",
        Instructions = "Make the story more engaging, fix grammar, and enhance the plot."
    });

// Create a workflow that connects writer to editor
Workflow workflow =
    AgentWorkflowBuilder
        .BuildSequential(writer, editor);

AIAgent workflowAgent = await workflow.AsAgentAsync();

Console.Write("Please enter your story title :");
var prompt = Console.ReadLine();




// Enhanced animated loading indicator with spinner and progress bar
var loading = true;
var loadingTask = Task.Run(async () =>
{
    string[] spinner = { "|", "/", "-", "\\" };
    int barLength = 100;
    int count = 0;
    while (loading)
    {
        int progress = (count % (barLength + 1));
        string bar = new string('█', progress) + new string(' ', barLength - progress);
        string spin = spinner[count % spinner.Length];

        // Save current color
        var prevColor = Console.ForegroundColor;

        // Write spinner and label in default color
        Console.Write($"\ragent working {spin} [");

        // Set color for progress bar
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(bar);

        // Restore color and close bracket
        Console.ForegroundColor = prevColor;
        Console.Write("]");

        await Task.Delay(100);
        count++;
    }
    Console.Write("\r" + new string(' ', 120) + "\r"); // Clear the line
});

AgentRunResponse response = await workflowAgent.RunAsync(prompt);

loading = false;
await loadingTask;

//AgentRunResponse response = await workflowAgent.RunStreamingAsync("Write a short story about a haunted house.");
Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine(response.Text);
Console.ResetColor();


[Description("Gets the author of the story.")]
string GetAuthor() => "Jack Torrance";

[Description("Formats the story for display.")]
string FormatStory(string title, string author, string story) =>
    $"Title: {title}\nAuthor: {author}\n\n{story}";
