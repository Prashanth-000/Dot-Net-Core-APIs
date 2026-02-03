using Backend_api.Data;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<DataBaseContext>(
    options=>options.UseSqlServer(builder.Configuration.GetConnectionString("dbConnection"))
    );
builder.Services.AddCors(options =>
{
    options.AddPolicy("OpenCors",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("OpenCors");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
