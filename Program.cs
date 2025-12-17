using FolderApi.Services;
using Microsoft.Extensions.Options;
using System.Text;
// using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Login.Services;
// using LogViewerApi.Data;
using Microsoft.EntityFrameworkCore;
using LogViewerApi.Services;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Logging.ClearProviders();
builder.Logging.AddConsole();    
builder.Logging.AddLog4Net(); 

builder.Services.AddSingleton<FolderState>();
builder.Services.AddSingleton<IFolderService, FolderService>();
builder.Services.AddHostedService<FolderStartupWorker>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILogParsingService, LogParserService>();
// builder.Services.AddDbContext<LogDbContext>(options=>
// {
//     options.UseSqlite("Data Source=logs.db");
// });

builder.Services.AddScoped<LogParserService>();
builder.Services.AddScoped<ILogParsingService, LogParserService>(); 

var frontendUrl = builder.Configuration.GetValue<string>("FrontendSettings:Url") ?? "http://localhost:4200";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(frontendUrl)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// builder.Services.AddCors(options=>
// {
//     options.AddPolicy("Allow All", builder =>
//     {
//         builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
//     });
// });


builder.Services.Configure<FormOptions>(x =>
{
    x.ValueLengthLimit = int.MaxValue;
    x.MultipartBodyLengthLimit = long.MaxValue; 
    x.MultipartHeadersLengthLimit = int.MaxValue;
});


var jwtSettings = builder.Configuration.GetSection("JwtSettings");
// Fallback key if config is missing (prevents crash during dev)
var keyStr = jwtSettings["Key"]; 
var key = Encoding.UTF8.GetBytes(keyStr);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

var app = builder.Build();

// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<LogDbContext>();
//     db.Database.EnsureCreated();
// }

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting();
app.UseCors("AllowFrontend");
// app.UseCors("Allow All");
app.UseAuthentication();
app.UseAuthorization();
//app.UseHttpsRedirection();
app.MapControllers();

app.MapGet("/", () =>
{
    // Console.WriteLine("Hello");
    return "Backend Running";
});

app.Run();
