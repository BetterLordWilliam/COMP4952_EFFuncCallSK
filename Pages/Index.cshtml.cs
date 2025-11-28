using System.ClientModel;
using Azure.AI.OpenAI;
using EfFuncCallSK.Plugins;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using OpenAI;

namespace EfFuncCallSK.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IConfiguration _config;

    [BindProperty]
    public string? Reply { get; set; }

    [BindProperty]
    public string? Service { get; set; }
    private readonly Kernel _kernel;

    public IndexModel(ILogger<IndexModel> logger, IConfiguration config, Kernel kernel)
    {
        _logger = logger;
        _config = config;
        _kernel = kernel;
    }

    public void OnGet() { }

    // action method that receives prompt from the form
    public async Task<IActionResult> OnPostAsync(string prompt)
    {
        // call the Azure Function
        var response = await CallFunction(prompt);
        Reply = response;
        return Page();
    }

    private async Task<string> CallFunction(string question)
    {    
        _kernel.Plugins.AddFromType<StudentPlugin>();

        // Create chat history
        ChatHistory history = [];
        // Get chat completion service
        var chatCompletionService = _kernel.GetRequiredService<IChatCompletionService>();
        // Get user input
        history.AddUserMessage(question);
        // Enable auto function calling
        OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
        {
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
        };
        // Get the response from the AI
        var result = chatCompletionService.GetStreamingChatMessageContentsAsync(
            history,
            executionSettings: openAIPromptExecutionSettings,
            kernel: _kernel
        );
        string fullMessage = "";
        await foreach (var content in result)
        {
            fullMessage += content.Content;
        }
        // Add the message to the chat history
        history.AddAssistantMessage(fullMessage);
        return fullMessage;
    }
}
