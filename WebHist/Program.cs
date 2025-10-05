using System.Reflection;
using Domain.Models;
using DataAccess.Wrapper;
using Domain.Interfaces;
using DataAccess.Repositories;
using BusinessLogic.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using System.IO;

namespace WebHist
{
    /// <summary>
    /// The main program class for the WebHist application.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// <param name="args">Command line arguments.</param>
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Угадай Правителя: Императорский API",
                    Description = "Эпоха за эпохой: отгадывание правителя России и открытие захватывающих исторических фактов.",
                    Contact = new OpenApiContact
                    {
                        Name = "Палата Технической Поддержки",
                        Url = new Uri("https://imperator.quiz/support")
                    },
                    License = new OpenApiLicense
                    {
                        Name = "Императорский Указ о Лицензировании © 2025",
                        Url = new Uri("https://imperator.quiz/license/terms")
                    }
                });

                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
            });

            builder.Services.AddDbContext<HistoryContext>(options =>
               options.UseSqlServer(
                   connectionString: "Server=DESKTOP-7AQICGU;Database=history;User Id=sa;Password=1;TrustServerCertificate=true;"
               )
           );

            // Регистрация DbContext (из appsettings.json)
            builder.Services.AddDbContext<HistoryContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );

            // Регистрация репозиториев
            builder.Services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();  // Упрощенная регистрация

            // Регистрация сервисов бизнес-логики
            builder.Services.AddScoped<IUserService, UserService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}

