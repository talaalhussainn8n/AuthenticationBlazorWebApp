using AuthenticationDatabase;
using AuthenticationDatabase.Models;
using AuthenticationUI;
using AuthenticationUI.Components;
using AuthenticationUI.Models;
using AuthenticationUI.OpenApi;
using AuthenticationUI.Tools;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(settings =>
{
    settings.Title = "Authentication API";
    settings.Description = "API-Endpunkte für Registrierung und Authentifizierung.";
    settings.Version = "v1";
    settings.OperationProcessors.Add(new EndpointMetadataOperationProcessor());
});

// Add DbContext to the container.
builder.Services.AddDbContext<AuthenticationDb>(options =>
{
    var connectionString = builder.Configuration.GetValue<string>(LocalConfigNames.DbConnection);
    options.UseNpgsql(connectionString);
});

// Add Controllers to the container.
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseOpenApi();
    app.UseSwaggerUi();
    app.MapScalarApiReference(options =>
        options.WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json"));
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();
app.UseRouting();
app.MapControllers();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(AuthenticationUI.Client._Imports).Assembly);

app.MapPost("/login", async Task<Results<Created<Response<RegisterLogin>>, Conflict<ProblemDetails>, InternalServerError<ProblemDetails>>> (AuthenticationDb dbContext, LoginRequest loginRequest) =>
{
    try
    {
        RegisterLogin registerLogin = Mapper.CreateRegisterLogin(loginRequest);

        await dbContext.RegisterLogin.AddAsync(registerLogin);
        await dbContext.SaveChangesAsync();

        var response = new Response<RegisterLogin>
        {
            Message = "Login registered successfully.",
            Payload = registerLogin,
        };

        return TypedResults.Created("/login", response);
    }
    catch (DbUpdateException)
    {
        return TypedResults.Conflict(new ProblemDetails
        {
            Title = "Conflict",
            Detail = "Dieser Benutzername ist bereits vergeben.",
            Status = StatusCodes.Status409Conflict,
            Instance = "/login"
        });
    }
}).WithTags("Authentication")
  .WithSummary("Registriert einen Benutzer.")
  .WithDescription("Legt einen Benutzer an und speichert das Passwort gehasht.")
  .Produces<Response<RegisterLogin>>(StatusCodes.Status201Created)
  .ProducesProblem(StatusCodes.Status409Conflict)
  .ProducesProblem(StatusCodes.Status500InternalServerError);

app.Run();