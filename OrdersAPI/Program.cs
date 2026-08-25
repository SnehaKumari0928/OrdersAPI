
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Authorization;
using OrdersAPI.Filters;
using OrdersAPI.Infrastructure;
using OrdersAPI.Repositories;
using OrdersAPI.Services;
using OrdersAPI.Validation;

namespace OrdersAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<ApiExceptionFilter>();
            });

            builder.Services.AddDbContext<OrdersDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("Orders") ?? "Data Source=orders.db"));

            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddSingleton<IClock, SystemClock>();
            builder.Services.AddSingleton<DiscountCalculator>();
            builder.Services.AddHttpClient<IPricingClient, HttpPricingClient>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration["PricingApi:BaseUrl"] ?? "https://pricing.internal.example.com");
            });

            builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();

            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.Requirements.Add(new AdminOnlyRequirement()));
            });
            builder.Services.AddSingleton<IAuthorizationHandler, AdminOnlyHandler>();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
