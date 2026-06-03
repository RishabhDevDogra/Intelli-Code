
using Intelli_Code.Persistence;
using Intelli_Code.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.UseVector()));

// Semantic Kernel — OpenAI embeddings + chat
var openAiApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (string.IsNullOrWhiteSpace(openAiApiKey))
{
    throw new InvalidOperationException("Missing OPENAI_API_KEY environment variable.");
}
var configuredBaseUrl = builder.Configuration["OpenAI:BaseUrl"];
var openAiBaseUrl = string.IsNullOrWhiteSpace(configuredBaseUrl)
    ? Environment.GetEnvironmentVariable("OPENAI_BASE_URL")
    : configuredBaseUrl;
var embeddingModel = builder.Configuration["OpenAI:EmbeddingModel"]!;
var chatModel = builder.Configuration["OpenAI:ChatModel"]!;

HttpClient? openAiHttpClient = null;
if (!string.IsNullOrWhiteSpace(openAiBaseUrl))
{
    openAiHttpClient = new HttpClient
    {
        BaseAddress = new Uri(openAiBaseUrl)
    };
}

builder.Services.AddKernel()
    .AddOpenAIEmbeddingGenerator(embeddingModel, openAiApiKey, httpClient: openAiHttpClient)
    .AddOpenAIChatCompletion(chatModel, openAiApiKey, httpClient: openAiHttpClient);

// App services
builder.Services.AddScoped<EmbeddingService>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddScoped<SearchService>();
builder.Services.AddScoped<RagService>();
builder.Services.AddScoped<DocumentChunkService>();

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.MapRazorPages();

app.Run();
