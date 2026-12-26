using Basket.API;
using Basket.API.Features.Baskets;
using Basket.API.Options;
using Basket.API.Repositories;
using MicroService.Shared.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptionsExt();
builder.Services.AddRedisServiceExt();

builder.Services.AddVersioningExt();
builder.Services.AddSwaggerExt();

builder.Services.AddCommonServiceExtension(typeof(BasketAssembly));
builder.Services.AddAuthenticationExt();

var app = builder.Build();

app.AddBasketGroupEndpointExtension();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerExt();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.Run();