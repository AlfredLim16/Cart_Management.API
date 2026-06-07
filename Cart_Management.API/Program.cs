
using Cart_Management.API.Middleware;
using Cart_Management.ApplicationService;
using Cart_Management.Core.Validations;
using Cart_Management.DataService;

namespace Cart_Management.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

            // register existing bl and dl services
            // singleton para di mawala yung data sa InMemory habang naka-run
            builder.Services.AddSingleton<ICartDataService, InMemoryDataService>();
            builder.Services.AddSingleton<ICartValidation, CartValidation>();
            builder.Services.AddSingleton<ICartApplicationService, CartApplicationService>();

            // swagger and openapi
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Cart Management API",
                    Version = "v1",
                    Description = "RESTful API for Cart Management System"
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cart Management API v1");
                });
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            //global error handling
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.MapControllers();

            app.Run();
        }
    }
}
