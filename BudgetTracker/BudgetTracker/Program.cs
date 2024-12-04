using BudgetTracker.DbContexts;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Infrastructure.Middlewares;
using BudgetTracker.Services.DatabaseServices;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddTransient<IBudgetDbService, BudgetDbService>();
builder.Services.AddTransient<IPaymentDbService, PaymentDbService>();
builder.Services.AddDbContext<MainDbContext>(opt => opt.UseSqlServer("name=ConnectionStrings:LocalDB"));
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Error handling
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

app.UseMiddleware<GuidValidationMiddleware>();
app.UseMiddleware<PaginateValidationMiddleware>();

app.MapControllers();

app.Run();
