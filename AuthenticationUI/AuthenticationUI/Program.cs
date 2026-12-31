using AuthenticationDatabase;
using AuthenticationDatabase.Models;
using AuthenticationUI;
using AuthenticationUI.Components;
using AuthenticationUI.Models.Request;
using AuthenticationUI.OpenApi;
using AuthenticationUI.Tools;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Security.Claims;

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

// Add Validation services to the container.
builder.Services.AddValidation();

// Program.cs, vor builder.Build()
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie();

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
app.UseAuthentication();
app.MapControllers();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(AuthenticationUI.Client._Imports).Assembly);

app.MapPost("/register", async Task<Results<
    Created<Response<RegisterLogin>>,
    Conflict<ProblemDetails>>>
    (AuthenticationDb dbContext, LoginRequest loginRequest) =>
{
    try
    {
        RegisterLogin registerLogin = Mapper.CreateRegisterLogin(loginRequest);

        await dbContext.RegisterLogin.AddAsync(registerLogin);
        await dbContext.SaveChangesAsync();

        var response = new Response<RegisterLogin>
        {
            Message = "Login registered successfully.",
            Payload = registerLogin
        };

        return TypedResults.Created("/register", response);
    }
    catch (DbUpdateException)
    {
        return TypedResults.Conflict(new ProblemDetails
        {
            Title = "Conflict",
            Detail = "Dieser Benutzername ist bereits vergeben.",
            Status = StatusCodes.Status409Conflict,
            Instance = "/register"
        });
    }
}).WithTags("Authentication")
  .WithSummary("Registriert einen Benutzer.")
  .WithDescription("Legt einen Benutzer an und speichert das Passwort gehasht.")
  .Produces<Response<RegisterLogin>>(StatusCodes.Status201Created)
  .ProducesValidationProblem(StatusCodes.Status400BadRequest)
  .ProducesProblem(StatusCodes.Status409Conflict)
  .ProducesProblem(StatusCodes.Status500InternalServerError);

app.MapPost("/login", async Task<Results<Ok<Response<RegisterLogin>>, ProblemHttpResult>>
    (AuthenticationDb dbContext, LoginRequest request, HttpContext context) =>
{
    var user = await dbContext.RegisterLogin
        .SingleOrDefaultAsync(u => u.Benutzername == request.Username);

    if (user is null)
    {
        return TypedResults.Problem(new ProblemDetails
        {
            Title = "Unauthorized",
            Detail = "Benutzername oder Passwort ist ungültig.",
            Status = StatusCodes.Status401Unauthorized,
            Instance = "/login"
        });
    }

    var result = new PasswordHasher<RegisterLogin>()
        .VerifyHashedPassword(user, user.Passwort, request.Password);

    if (result == PasswordVerificationResult.Failed)
    {
        return TypedResults.Problem(new ProblemDetails
        {
            Title = "Unauthorized",
            Detail = "Benutzername oder Passwort ist ungültig.",
            Status = StatusCodes.Status401Unauthorized,
            Instance = "/login"
        });
    }

    var identity = new ClaimsIdentity(
        [new Claim(ClaimTypes.Name, user.Benutzername)],
        CookieAuthenticationDefaults.AuthenticationScheme);

    await context.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity), new AuthenticationProperties
        {
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1),
        });

    var response = new Response<RegisterLogin>
    {
        Message = "Login successful.",
        Payload = new RegisterLogin
        {
            Id = user.Id,
            Benutzername = user.Benutzername
        }
    };

    return TypedResults.Ok(response);
}).WithTags("Authentication")
.WithSummary("Authentifiziert einen Benutzer.")
.WithDescription("Authentifiziert einen Benutzer mit seinem Benutzernamen und Passwort.")
.Produces<Response<RegisterLogin>>(StatusCodes.Status200OK)
.ProducesProblem(StatusCodes.Status401Unauthorized);

app.MapPost("/logout", async Task<Ok<Response<RegisterLogin>>> (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    var response = new Response<RegisterLogin>
    {
        Message = "Logout successful.",
        Payload = new RegisterLogin()
    };

    return TypedResults.Ok(response);
}).WithTags("Authentication")
  .WithSummary("Loggt einen Benutzer aus.")
  .WithDescription("Beendet die Sitzung eines angemeldeten Benutzers.")
  .Produces(StatusCodes.Status200OK);

app.MapDelete("/delete-user", async Task<Results<Ok<Response<RegisterLogin>>, NotFound<ProblemDetails>, ProblemHttpResult>>
    (AuthenticationDb dbContext, HttpContext context) =>
{
    var username = context.User.Identity?.Name;
    if (string.IsNullOrEmpty(username))
        return TypedResults.Problem(new ProblemDetails
        {
            Title = "Unauthorized",
            Detail = "Benutzer ist nicht angemeldet.",
            Status = StatusCodes.Status401Unauthorized,
            Instance = "/delete-account"
        });

    var user = await dbContext.RegisterLogin
        .SingleOrDefaultAsync(u => u.Benutzername == username);

    if (user is null)
        return TypedResults.Problem(new ProblemDetails
        {
            Title = "Not Found",
            Detail = "Der Benutzerkonto wurde nicht gefunden.",
            Status = StatusCodes.Status404NotFound,
            Instance = "/delete-account"
        });

    dbContext.RegisterLogin.Remove(user);

    await dbContext.SaveChangesAsync();
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    var response = new Response<RegisterLogin>
    {
        Message = "Der Benutzerkonto wurde gelöscht.",
        Payload = new RegisterLogin
        {
            Id = user.Id,
            Benutzername = user.Benutzername
        }
    };

    return TypedResults.Ok(response);

}).WithTags("Authentication")
  .WithSummary("Löscht das Benutzerkonto des angemeldeten Benutzers.")
  .WithDescription("Löscht das Benutzerkonto des aktuell angemeldeten Benutzers und beendet die Sitzung.")
  .Produces<Response<RegisterLogin>>(StatusCodes.Status200OK)
  .ProducesProblem(StatusCodes.Status401Unauthorized)
  .ProducesProblem(StatusCodes.Status404NotFound);

app.Run();