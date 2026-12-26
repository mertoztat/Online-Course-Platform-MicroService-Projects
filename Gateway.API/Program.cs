using MicroService.Shared.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthenticationExt();

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// which routes need a token is written on the route ("AuthorizationPolicy") in appsettings.json.
// The token is forwarded as it is, the service behind checks it again and checks the roles.
app.UseAuthentication();
app.UseAuthorization();

app.MapReverseProxy();

app.Run();
