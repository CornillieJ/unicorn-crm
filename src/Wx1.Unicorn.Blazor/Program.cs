using Mapster;
using Wx1.Unicorn.Blazor.Components;
using Wx1.Unicorn.Blazor.Mappers;
using Wx1.Unicorn.Blazor.Services.Api;
using Wx1.Unicorn.Blazor.Services.Api.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

//Register Mapper
MappingConfig.RegisterMappings();
builder.Services.AddMapster();

// Register API services
builder.Services.AddHttpClient<ICrmApiService, CrmApiService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["CRMApiSettings:BaseUrl"] ?? "https://localhost:7001/"
    );
});

builder.Services.AddHttpClient<IPMApiService, PMApiService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["PMApiSettings:BaseUrl"] ?? "https://localhost:7259"
    );
});

builder.Services.AddSingleton<ITokenService, TokenService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
