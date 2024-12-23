using BudgetTracker.DbContexts;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.Middlewares;
using BudgetTracker.Services.DatabaseServices.BudgetService;
using BudgetTracker.Services.DatabaseServices.IncomeService;
using BudgetTracker.Services.DatabaseServices.PaymentService;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using BudgetTracker.Models.ErrorModels;
using BudgetTracker.Infrastructure.Requests.Utils;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddTransient<IBudgetDbService, BudgetDbService>();
builder.Services.AddTransient<IPaymentDbService, PaymentDbService>();
builder.Services.AddTransient<IIncomeDbService, IncomeDbService>();
builder.Services.AddDbContext<MainDbContext>(opt => opt.UseSqlServer("name=ConnectionStrings:LocalDB"));
builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(opt =>
{
    opt.InvalidModelStateResponseFactory = actionContext =>
        new UnprocessableEntityObjectResult(new ErrorModelUtils()
                .Create422ErrorModel(
                    actionContext.HttpContext.Request.Path,
                    builder.Configuration["Application:ErrorMessages:Model"]));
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

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseExceptionHandler();

app.UseMiddleware<RequestLoggerMiddleware>();
app.UseMiddleware<GuidValidationMiddleware>();
app.UseMiddleware<PaginateValidationMiddleware>();
app.UseMiddleware<DateRangeValidationMiddleware>();
app.UseMiddleware<SortingValidationMiddleware>();

app.MapControllers();

app.Run();

public partial class Program;