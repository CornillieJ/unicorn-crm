using Microsoft.EntityFrameworkCore;
using Wx1.Unicorn.Api.Crm.Extensions;
using Wx1.Unicorn.Api.Crm.Core.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddSqlServer().AddEfServices().AddIdentityWithJwtConfiguration().AddSwaggerWithJwt();

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "WorkPlace Experience 1 - Unicorn - Customer Relationship Management"
        );
        options.DefaultModelExpandDepth(0); 
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
