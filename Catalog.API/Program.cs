using System.Reflection;
using Catalog.API;
using Catalog.API.Features.Categories;
using Catalog.API.Features.Courses;
using Catalog.API.Options;
using Catalog.API.Repositories;
using MicroService.Shared.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptionsExt();
builder.Services.AddDatabaseServiceExt();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCommonServiceExtension(typeof(CatalogAssembly));



var app = builder.Build();
app.AddCategoryGroupEndpointExtension();
app.AddCourseGroupEndpointExtension();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.Run();
