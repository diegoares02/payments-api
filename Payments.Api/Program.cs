using Microsoft.EntityFrameworkCore;
using Payments.Application.Services;
using Payments.Application.UseCases.CreatePayment;
using Payments.Application.UseCases.GetPaymentStatus;
using Payments.Application.UseCases.ReceiveRiskEvaluation;
using Payments.Infrastructure.Data;
using Payments.Infrastructure.Data.Repositories;
using Payments.Infrastructure.Messaging;
using Payments.Infrastructure.Messaging.Kafka;
using Payments.Infrastructure.Simulators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICreatePaymentHandler, CreatePaymentHandler>();
builder.Services.AddScoped<IGetPaymentStatusHandler, GetPaymentStatusHandler>();
builder.Services.AddScoped<IReceiveRiskEvaluationHandler, ReceiveRiskEvaluationHandler>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IMessageProducer, KafkaProducer>();

builder.Services.AddHostedService<KafkaConsumer>();
builder.Services.AddHostedService<RiskEvaluationSimulator>();

var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings:DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("DefaultConnection connection string is not set in the environment variables.");
}

builder.Services.AddDbContext<PaymentsDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
        dbContext.Database.Migrate();
    }
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
