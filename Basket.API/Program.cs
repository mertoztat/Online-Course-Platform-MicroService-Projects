using MicroService.Bus.Extension;
using Basket.API;
using Basket.API.Consumers;
using Basket.API.Features.Baskets;
using Basket.API.Options;
using Basket.API.Repositories;
using Basket.API.Services;
using MicroService.Shared.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptionsExt();
builder.Services.AddRedisServiceExt();
builder.Services.AddServiceClientsExt();

builder.Services.AddVersioningExt();
builder.Services.AddSwaggerExt();

builder.Services.AddCommonServiceExtension(typeof(BasketAssembly));
builder.Services.AddAuthenticationExt();
builder.Services.AddMasstransitExt(bus => bus.AddConsumer<BasketOrderCreatedEventConsumer>());

var app = builder.Build();

app.AddBasketGroupEndpointExtension();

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