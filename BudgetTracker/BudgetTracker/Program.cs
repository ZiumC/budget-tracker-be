using BudgetTracker.DbContexts;
using BudgetTracker.Infrastructure.Filters;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.Middlewares;
using BudgetTracker.Services.AppServices.Budget;
using BudgetTracker.Services.AppServices.Income;
using BudgetTracker.Services.AppServices.Pagination;
using BudgetTracker.Services.AppServices.Payment;
using BudgetTracker.Services.BusinessServices.CategoryBusiness;
using BudgetTracker.Services.DatabaseServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddTransient<IBudgetDbService, BudgetDbService>();
builder.Services.AddTransient<IPaymentDbService, PaymentDbService>();
builder.Services.AddTransient<IIncomeDbService, IncomeDbService>();
builder.Services.AddTransient<ICategoryDbService, CategoryDbService>();
builder.Services.AddTransient<IPaginationDbService, PaginationDbService>();
builder.Services.AddTransient<IBudgetAppService, BudgetAppService>();
builder.Services.AddTransient<IIncomeAppService, IncomeAppService>();
builder.Services.AddTransient<IPaymentAppService, PaymentAppService>();
builder.Services.AddTransient<IPaginationAppService, PaginationAppService>();
builder.Services.AddTransient<ICategoryAppService, CategoryBusinessService>();
builder.Services.AddDbContext<MainDbContext>(opt => opt.UseSqlServer("name=ConnectionStrings:LocalDB"));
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
});
builder.Services.AddCors(options =>
{
    options.AddPolicy(
       name: "front",
       policy =>
        {
            policy.WithOrigins("http://127.0.0.1:62371", "https://127.0.0.1:62371");
            policy.WithExposedHeaders("X-Trace-Id");
            policy.WithHeaders("content-type");
            policy.WithMethods("GET", "POST", "PUT", "DELETE", "PATCH");
        });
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
app.UseCors("front");

app.UseAuthorization();

app.UseExceptionHandler();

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