using Rating.Application;
using Rating.Infrastructure;
using Rating.Infrastructure.Persistence;
using BuildingBlocks.Web;
using BuildingBlocks.Web.Auth;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.UseStructuredLogging("rating-api");

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddKeycloakAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddGlobalErrorHandling();
builder.Services.AddDefaultHealthChecks(builder.Configuration);
builder.Services.AddSwaggerWithJwt("Rating API");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<RatingDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseServiceDefaults();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rating API V1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
