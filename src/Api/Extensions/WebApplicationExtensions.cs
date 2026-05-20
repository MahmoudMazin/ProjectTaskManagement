using Asp.Versioning.ApiExplorer;
using ProjectTaskManagement.Api.Middleware;
using ProjectTaskManagement.Infrastructure.Persistence;
using ProjectTaskManagement.Infrastructure.Persistence.Seed;
using Serilog;

namespace ProjectTaskManagement.Api.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
                foreach (var description in provider.ApiVersionDescriptions)
                {
                    options.SwaggerEndpoint(
                        $"/swagger/{description.GroupName}/swagger.json",
                        description.GroupName.ToUpperInvariant());
                }
            });
        }

        app.UseSerilogRequestLogging();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }

    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        await app.Services.MigrateDatabaseAsync();
        await IdentityRoleSeeder.SeedAsync(app.Services);
        await DemoDataSeeder.SeedAsync(app.Services, app.Environment);
    }
}
