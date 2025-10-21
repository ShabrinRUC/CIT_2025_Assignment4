using Assignment4.DataServiceLayer;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI; // Add this using directive
using Swashbuckle.AspNetCore.Swagger;   // Add this using directive

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<NorthwindContext>();
builder.Services.AddScoped<DataService>();

var app = builder.Build();

app.UseSwagger(); // This requires Swashbuckle.AspNetCore.Swagger middleware
app.UseSwaggerUI(); // This now works with the added using directives

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run("http://localhost:5001");
