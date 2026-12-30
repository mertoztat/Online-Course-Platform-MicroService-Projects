using MicroService.Bus.Extension;
using System.Reflection;
using Catalog.API;
using Catalog.API.Consumers;
using Catalog.API.Features.Categories;
using Catalog.API.Features.Courses;
using Catalog.API.Options;
using Catalog.API.Repositories;
using MicroService.Shared.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptionsExt();
builder.Services.AddDatabaseServiceExt();

builder.Services.AddVersioningExt();
builder.Services.AddSwaggerExt();
builder.Services.AddCommonServiceExtension(typeof(CatalogAssembly));
builder.Services.AddAuthenticationExt();
builder.Services.AddMasstransitExt(bus => bus.AddConsumer<CoursePictureUploadedEventConsumer>());



var app = builder.Build();
app.AddCategoryGroupEndpointExtension();
app.AddCourseGroupEndpointExtension();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerExt();
}

// not in development: the services call each other over http, and a redirect to https drops the token
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();


app.Run();
