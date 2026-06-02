using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ToDoManagerAPI.Migrations.Seeding;
using ToDoManagerAPI.Models;
using ToDoManagerAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevEnvironmentAllowFrontEnd", policy =>
    {
        policy
        .WithOrigins("*")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

builder.Services.AddScoped<ToDoItemValidationService>();
builder.Services.AddScoped<ToDoService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<APIUserManager>();

var identityOptionsSection = builder.Configuration.GetSection("IdentityOptions");
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = IdentityConstants.BearerScheme;
    options.DefaultChallengeScheme = IdentityConstants.BearerScheme;
    options.DefaultScheme = IdentityConstants.BearerScheme;
});

builder.Services.AddAuthorization();
builder.Services.AddIdentityApiEndpoints<APIUser>(options =>
{
    identityOptionsSection.Bind(options);
})
.AddEntityFrameworkStores<ToDoManagerDbContext>();

builder.Services.ConfigureAll<BearerTokenOptions>(options =>
{
    options.BearerTokenExpiration = TimeSpan.FromSeconds(30);
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ToDoManagerDbContext>(options =>
    options.UseSqlite("Data Source=todos.db"));

var app = builder.Build();
app.MapIdentityApi<APIUser>();

if (app.Environment.IsDevelopment())
{
    app.UseCors("DevEnvironmentAllowFrontEnd");
    app.MapOpenApi();
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<ToDoManagerDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<APIUserManager>();
        db.Database.EnsureCreated();
        if (!db.Users.Any())
        {
            // this is async, no need to wait for it though, just seed in the background
            DbSeeding.SeedUsers(userManager);
        }

        app.MapGet("/api/dev/users", (UserService userService) => TypedResults.Ok(userService.GetUsers()));
        app.MapGet("/api/dev/todos", (ToDoService todoService) => TypedResults.Ok(todoService.GetAllToDos()));
    }

}

app.UseAuthentication();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();

app.Run();