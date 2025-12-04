using BudgetTracker.DbContexts;
using BudgetTracker.Infrastructure.Authorization.Handlers;
using BudgetTracker.Infrastructure.Authorization.Policies;
using BudgetTracker.Infrastructure.Filters;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.Middlewares;
using BudgetTracker.Repositories;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices;
using BudgetTracker.Services.AppServices.Interfaces;
using BudgetTracker.Services.AuthServices;
using BudgetTracker.Services.AuthServices.Interfaces;
using BudgetTracker.Services.EmailServices;
using BudgetTracker.Services.EmailServices.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Sinks.Elasticsearch;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build();

if (!config.GetValue<bool>("Application:IsDev"))
{
    var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
    var caCert = new X509Certificate2(config["ElasticSearch:CaPath"]!);

    // Build logger
    Log.Logger = new LoggerConfiguration()
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithThreadId()
        .WriteTo.Console()
        .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(config["ElasticSearch:Uri"]!))
        {
            ModifyConnectionSettings = x => x
                .ServerCertificateValidationCallback((sender, cert, chain, errors) =>
                {
                    return cert != null && cert.Issuer == caCert.Issuer;
                })
                .BasicAuthentication(
                    config["ElasticSearch:Username"],
                    config["ElasticSearch:Password"]),
            AutoRegisterTemplate = true,
            IndexFormat = $"budget-tracker-be-{environment?.ToLower()}-{DateTime.UtcNow:yyyy-MM}",
            NumberOfReplicas = 1,
            NumberOfShards = 2
        })
        .ReadFrom.Configuration(builder.Configuration)
        .CreateLogger();

    builder.Host.UseSerilog();
}

// Add services to the container.
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddTransient<IBudgetRepository, BudgetRepository>();
builder.Services.AddTransient<IPaymentRepository, PaymentRepository>();
builder.Services.AddTransient<IUserRepository, UserRepository>();
builder.Services.AddTransient<IIncomeRepository, IncomeRepository>();
builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();
builder.Services.AddTransient<IPaginationRepository, PaginationRepository>();
builder.Services.AddTransient<IBudgetAppService, BudgetAppService>();
builder.Services.AddTransient<IUserAppService, UserAppService>();
builder.Services.AddTransient<IIncomeAppService, IncomeAppService>();
builder.Services.AddTransient<IPaymentAppService, PaymentAppService>();
builder.Services.AddTransient<IPaginationAppService, PaginationAppService>();
builder.Services.AddTransient<ICategoryAppService, CategoryAppService>();
builder.Services.AddTransient<IStatisticsAppService, StatisticsAppService>();
builder.Services.AddTransient<IAuthorizationRepository, AuthorizationRepository>();
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddTransient<BudgetTracker.Services.AuthServices.Interfaces.IAuthorizationService, AuthorizationService>();
builder.Services.AddSingleton<IAuthorizationHandler, EmailVerifiedHandler>();
builder.Services.AddScoped<ITotpService, TotpService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddDbContext<MainDbContext>(opt => opt.UseSqlServer("name=ConnectionStrings:MainDb"));
builder.Services.AddDbContext<AuthorizationDbContext>(opt => opt.UseSqlServer("name=ConnectionStrings:AuthorizationDb"));
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(opt =>
{
    opt.InvalidModelStateResponseFactory = actionContext => new ModelStateFeatureFilter();
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Budget Tracker API",
        Version = "v1",
        Description = "Web API documentation."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "JWT Authentication",
        Description = "Enter your JWT token",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        BearerFormat = "JWT"
    };
    c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);

    var securityRequirement = new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id= JwtBearerDefaults.AuthenticationScheme
                },
            },
            []
        }
    };

    c.AddSecurityRequirement(securityRequirement);
});

builder.Services.AddAuthorization(options =>
{
    AuthorizationPolicies.AddPolicies(options);
});
builder.Services.AddTransient<IAuthorizationHandler, OwnerHandler>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(1),
        ValidIssuer = config["Jwt:Issuer"],
        ValidAudience = config["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:SecretKey"]!))
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var env = context.HttpContext.RequestServices
                    .GetRequiredService<IWebHostEnvironment>();

            string? token = string.Empty;

            if (env.IsDevelopment())
            {
                string? authHeader = context.Request.Headers["Authorization"]
                    .FirstOrDefault();
                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer"))
                {
                    token = authHeader["Bearer ".Length..].Trim();
                }

                if (context.Request.Cookies.ContainsKey("AccessToken"))
                {
                    token = context.Request.Cookies["AccessToken"];
                }
            }
            else
            {
                if (context.Request.Cookies.ContainsKey("AccessToken"))
                {
                    token = context.Request.Cookies["AccessToken"];
                }
            }

            context.Token = token;

            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Append("x-token-expired", "true");
            }

            return Task.CompletedTask;
        }
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(
       name: "front",
       policy =>
        {
            policy
                .WithOrigins(config["Frontend:http"]!, config["Frontend:https"]!)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;

    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// Error handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseCors("front");

app.UseAuthentication();
app.UseMiddleware<UserContextMiddleware>();
app.UseAuthorization();

app.UseExceptionHandler();

app.UseMiddleware<JwtBlacklistMiddleware>();
app.UseMiddleware<RequestLoggerMiddleware>();
app.UseMiddleware<CreateHeaderMiddleware>();
app.UseMiddleware<GuidValidationMiddleware>();
app.UseMiddleware<PaginateValidationMiddleware>();
app.UseMiddleware<OrderValidationMiddleware>();
app.UseMiddleware<DateQueryValidationMiddleware>();
app.UseMiddleware<ModelStateValidationMiddleware>();

app.MapControllers();

app.Run();

public partial class Program;