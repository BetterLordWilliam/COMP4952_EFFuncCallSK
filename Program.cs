using System.ClientModel;
using EfFuncCallSK.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder
    .Services.AddDefaultIdentity<IdentityUser>(options =>
        options.SignIn.RequireConfirmedAccount = true
    )
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages();

var ghModel = builder.Configuration["GitHub:Model"]!;
var ghEndpoint = builder.Configuration["GitHub:Endpoint"]!;
var ghApiKey = builder.Configuration["GitHub:PAT"]!;

var atkModel = builder.Configuration["AiToolkit:Model"]!;
var atkEndpoint = builder.Configuration["AiToolkit:Endpoint"]!;
var atkApiKey = builder.Configuration["AiToolkit:ApiKey"]!;

var ollamaModel = builder.Configuration["Ollama:Model"]!;
var ollamaEndpoint = builder.Configuration["Ollama:Endpoint"]!;
var ollamaApiKey = builder.Configuration["Ollama:ApiKey"]!;

var defaultProvider = builder.Configuration["AIProviderDefault"]!;

// var client = new OpenAIClient(new ApiKeyCredential(ghApiKey), new OpenAIClientOptions { Endpoint = new Uri(ghEndpoint) });

OpenAIClient? client = null;

if (string.Equals(defaultProvider, "AiToolkit", StringComparison.OrdinalIgnoreCase))
{
    client = new OpenAIClient(
        new ApiKeyCredential(atkApiKey),
        new OpenAIClientOptions { Endpoint = new Uri(atkEndpoint) }
    );
}
else if (string.Equals(defaultProvider, "GitHub", StringComparison.OrdinalIgnoreCase))
{
    client = new OpenAIClient(
        new ApiKeyCredential(ghApiKey),
        new OpenAIClientOptions { Endpoint = new Uri(ghEndpoint) }
    );
}
else if (string.Equals(defaultProvider, "Ollama", StringComparison.OrdinalIgnoreCase))
{
    client = new OpenAIClient(
        new ApiKeyCredential(ollamaApiKey),
        new OpenAIClientOptions { Endpoint = new Uri(ollamaEndpoint) }
    );
    // builder.Services.AddOllamaChatCompletion(ollamaModel, new Uri(ollamaEndpoint));
}
else
{
    throw new Exception("No valid AI provider configured.");
}

var kernel = builder.Services.AddKernel();

// Check if the default provider is Ollama
if (string.Equals(defaultProvider, "Ollama", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddOllamaChatCompletion(ollamaModel, new Uri(ollamaEndpoint));
}
else
{
    kernel.AddOpenAIChatCompletion(ghModel, client);
}

 builder.Services.AddLogging(c => c.AddDebug().SetMinimumLevel(LogLevel.Trace));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
