using Microsoft.EntityFrameworkCore;
using PlacesApp.DAL.Context;
using PlacesApp.DAL.Interfaces;
using PlacesApp.DAL.Repositories;
using PlacesApp.BLL.Interfaces;
using PlacesApp.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<PlacesDbContext>(options =>
    options.UseInMemoryDatabase("PlacesTestDb"));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IPlaceService, PlaceService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();