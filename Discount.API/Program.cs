using Discount.API;
using Discount.API.Consumers;
using Discount.API.Features.Discounts;
using Discount.API.Options;
using Discount.API.Repositories;
using MicroService.Bus.Extension;
using MicroService.Shared.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptionsExt();
builder.Services.AddDatabaseServiceExt();

builder.Services.AddVersioningExt();
builder.Services.AddSwaggerExt();
builder.Services.AddCommonServiceExtension(typeof(DiscountAssembly));
builder.Services.AddAuthenticationExt();
builder.Services.AddMasstransitExt(bus =>
    bus.AddConsumer<DiscountOrderCreatedEventConsumer>((_, consumer) => consumer.ConcurrentMessageLimit = 1));

var app = builder.Build();

app.AddDiscountGroupEndpointExtension();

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
