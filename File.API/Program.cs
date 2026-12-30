using MicroService.Bus.Extension;
using File.API;
using File.API.Consumers;
using File.API.Features.Files;
using File.API.Repositories;
using MicroService.Shared.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddStorageServiceExt();

builder.Services.AddVersioningExt();
builder.Services.AddSwaggerExt();
builder.Services.AddCommonServiceExtension(typeof(FileAssembly));
builder.Services.AddAuthenticationExt();
builder.Services.AddMasstransitExt(bus => bus.AddConsumer<UploadCoursePictureCommandConsumer>());

var app = builder.Build();

// the store checks wwwroot, resolving it here makes a missing folder fail when the application starts
app.Services.GetRequiredService<IFileStore>();

// serves wwwroot, so the uploaded files are available at {host}/files/{fileName}
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context =>
    {
        // the browser must not guess another content type than the one of the extension
        context.Context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    }
});

app.AddFileGroupEndpointExtension();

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
