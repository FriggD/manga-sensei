using Microsoft.EntityFrameworkCore;
using MangaSensei.Core.Interfaces;
using MangaSensei.Core.Services;
using MangaSensei.Infrastructure.Data;
using MangaSensei.Infrastructure.Repositories;
using MangaSensei.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

// Database
builder.Services.AddDbContext<MangaSenseiDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();
builder.Services.AddScoped<IGapRepository, GapRepository>();
builder.Services.AddScoped<IKataRepository, KataRepository>();
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IDocumentChunkRepository, DocumentChunkRepository>();

// Core services
builder.Services.AddScoped<ICodeAnalysisService, CodeAnalysisService>();
builder.Services.AddScoped<IContext7Service, Context7MCPService>();
builder.Services.AddScoped<IGapManagementService, GapManagementService>();
builder.Services.AddScoped<IKataGenerationService, KataGenerationService>();
builder.Services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();
builder.Services.AddScoped<IRAGService, RAGService>();

// Production vs Development services
if (builder.Environment.IsProduction())
{
    builder.Services.AddScoped<ILLMService, OpenAILLMService>();
    builder.Services.AddScoped<IVectorIndexService, OpenAIVectorIndexService>();
}
else
{
    builder.Services.AddScoped<ILLMService, LLMService>();
    builder.Services.AddScoped<IVectorIndexService, VectorIndexService>();
}

// Pattern detectors
builder.Services.AddScoped<IPatternDetector, CSharpPatternDetector>();
builder.Services.AddScoped<IPatternDetector, PythonPatternDetector>();
builder.Services.AddScoped<IPatternDetector, JavaScriptPatternDetector>();

// Health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<MangaSenseiDbContext>();

// CORS for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("Development", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("Development");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapHealthChecks("/health");

// Ensure database is created
/*
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MangaSenseiDbContext>();
    await context.Database.EnsureCreatedAsync();
}
*/

app.Run();