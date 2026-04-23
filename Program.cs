using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UserManagementApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware order matters:
app.UseErrorHandling();          // 1. Error handling first
app.UseTokenAuthentication();    // 2. Authentication next
app.UseRequestResponseLogging(); // 3. Logging last

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
