using BookManagement.Interfaces;
using BookManagement.Repositories;
using BookManagement.Services;

namespace BookManagement.Extensions
{
    /// <summary>
    /// Extension methods for service configuration
    /// </summary>
    public static class ServiceExtensions
    {
        /// <summary>
        /// Configure CORS policy
        /// </summary>
        public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration)
        {
            var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
                ?? new[] { "http://localhost:4200" };

            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    builder
                        .WithOrigins(allowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                });
            });

            return services;
        }

        /// <summary>
        /// Register application services
        /// </summary>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register repositories
            services.AddSingleton<IBookRepository, BookRepository>();

            // Register services
            services.AddScoped<IBookService, BookService>();

            return services;
        }

        /// <summary>
        /// Configure Swagger documentation
        /// </summary>
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Book Management API",
                    Version = "v1",
                    Description = "A RESTful API for managing books with CRUD operations",
                    Contact = new Microsoft.OpenApi.Models.OpenApiContact
                    {
                        Name = "Book Management Team",
                        Email = "support@bookmanagement.com"
                    }
                });

                // Include XML comments if available
                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }
            });

            return services;
        }
    }
}
