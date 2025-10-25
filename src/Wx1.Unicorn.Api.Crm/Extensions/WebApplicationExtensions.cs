using Swashbuckle.AspNetCore.SwaggerUI;
namespace Wx1.Unicorn.Api.Crm.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>
    /// This method enables and starts swagger if run in development environment
    /// </summary>
    /// <param name="app"></param>
    /// <returns>The app, to allow method chaining</returns>
    public static WebApplication UseSwaggerWithJwt(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c => {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Unicorn API");
                c.DocExpansion(DocExpansion.None);
            });
        }
        
        return app;
    }
}
