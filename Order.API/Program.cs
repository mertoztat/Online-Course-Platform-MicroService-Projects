using MicroService.Shared.Extension;
using Order.API.Endpoints.Orders;
using Order.Application;
using Order.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructureServiceExt();

builder.Services.AddVersioningExt();
builder.Services.AddSwaggerExt();
// the handlers and validators live in the Application layer, so that assembly is scanned
builder.Services.AddCommonServiceExtension(typeof(ApplicationAssembly));
builder.Services.AddAuthenticationExt();

var app = builder.Build();

app.AddOrderGroupEndpointExtension();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerExt();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.Run();
