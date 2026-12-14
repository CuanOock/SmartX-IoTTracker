using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartX.Api.Data;
using SmartX.Api.Services;

namespace SmartX.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=smartx.db"));

            builder.Services.AddScoped<DbSeeder>();
            builder.Services.AddSingleton<PredictiveEngine>();
            builder.Services.AddSingleton<DeviceStateManager>();
            builder.Services.AddSingleton<MeshTopologyService>();

            builder.Services.AddHostedService<TelemetrySimulationService>();
            builder.Services.AddHostedService<TelemetryProcessorService>();

            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            });

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://securetoken.google.com/smartx-2a811";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "https://securetoken.google.com/smartx-2a811",
            ValidateAudience = true,
            ValidAudience = "smartx-2a811",
            ValidateLifetime = true
        };
    });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                });
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
                await seeder.SeedAsync();

                var stateManager = app.Services.GetRequiredService<DeviceStateManager>();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                foreach (var sensor in db.Sensors)
                {
                    stateManager.RegisterDevice(sensor);
                }

                foreach (var record in db.TelemetryRecords)
                {
                    stateManager.HistoricalLogs[record.Timestamp] = record;
                }
            }

            app.UseCors("AllowAll");

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}