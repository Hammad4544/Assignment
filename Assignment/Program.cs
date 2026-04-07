
using Assignment.BackgroundServices;
using Assignment.Repositories.Implementation;
using Assignment.Repositories.InterFaces;
using Assignment.Services.Implementation;
using Assignment.Services.Interfaces;

namespace Assignment
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //DI
            builder.Services.AddHttpClient();
            builder.Services.AddSingleton<ICountryRepo, CountryRepository>();
            builder.Services.AddScoped<ICountryService, CountryService>();
            builder.Services.AddScoped<IIpService, IpService>();
            builder.Services.AddSingleton<ILogRepository, LogRepository>();
            builder.Services.AddScoped<ILogService, LogService>();
            builder.Services.AddHostedService<CleanupService>();
            builder.Services.AddScoped<ITempBlockService, TempBlockService>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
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
