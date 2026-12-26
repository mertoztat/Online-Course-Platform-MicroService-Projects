using MicroService.Shared.Extension;
using Payment.API;
using Payment.API.Features.Payments;
using Payment.API.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptionsExt();
builder.Services.AddPaymentServiceExt();

builder.Services.AddVersioningExt();
builder.Services.AddSwaggerExt();
builder.Services.AddCommonServiceExtension(typeof(PaymentAssembly));
builder.Services.AddAuthenticationExt();

var app = builder.Build();

app.AddPaymentGroupEndpointExtension();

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
