using BackEnd.Data;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

app.MapGet("/services", async (AppDbContext db) =>
{
    return await db.Services.ToListAsync();
});

app.MapPost("/services", async (AppDbContext db, BackEnd.Models.Service service) =>
{
    db.Services.Add(service);
    await db.SaveChangesAsync();
    return Results.Created($"/services/{service.Id}", service);
});


app.Run();
