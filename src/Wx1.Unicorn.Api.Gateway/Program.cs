using Wx1.Unicorn.Api.Crm.Core.Entities;
using Wx1.Unicorn.Api.Gateway.Core.Services;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api;
using Wx1.Unicorn.Api.Gateway.Core.Services.Api.Interfaces;
using Wx1.Unicorn.Api.Gateway.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddSqlServer().AddEfServices().AddIdentityWithJwtConfiguration().AddSwaggerWithJwt();

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<ICrmApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["CRMApiSettings:BaseUrl"] ?? "https://localhost:7127"
    );
});
builder.Services.AddHttpClient<IPmApiService, ApiService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["PMApiSettings:BaseUrl"] ?? "https://localhost:7259"
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "WorkPlace Experience 1 - Unicorn - Gateway"
        );
        options.DefaultModelExpandDepth(0);
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
