
using Intelli_Code.Persistence;
using Microsoft.EntityFrameworkCore;
using Intelli_Code.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.UseVector()));

builder.Services.AddControllers();

builder.Services.AddScoped<DocumentChunkService>();

var app = builder.Build();

app.MapControllers();

app.Run();
