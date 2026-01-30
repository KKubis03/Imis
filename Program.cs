
using System.Globalization;
using System.Text;
using Imis.Data;
using Imis.Data.Models;
using Imis.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace Imis
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var rootCulture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = rootCulture;
            CultureInfo.DefaultThreadCurrentUICulture = rootCulture;

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<MyDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DatabaseContext")));

            builder.Services.AddAuthorization();
            builder.Services.AddIdentityApiEndpoints<IdentityUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<MyDbContext>();


            // Services
            builder.Services.AddScoped<PatientService>();
            builder.Services.AddScoped<AppointmentService>();
            builder.Services.AddScoped<DepartmentService>();
            builder.Services.AddScoped<DiscountService>();
            builder.Services.AddScoped<AppointmentStatusService>();
            builder.Services.AddScoped<DoctorService>();
            builder.Services.AddScoped<SpecializationService>();
            builder.Services.AddScoped<SettingService>();
            builder.Services.AddScoped<DoctorScheduleService>();
            builder.Services.AddScoped<AppointmentDetailsService>();
            builder.Services.AddScoped<AppoinmentTypeService>();
            builder.Services.AddScoped<PriceListService>();
            builder.Services.AddScoped<PaymentMethodService>();
            builder.Services.AddScoped<InvoiceStatusService>();
            builder.Services.AddScoped<InvoiceService>();
            builder.Services.AddScoped<UserService>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            var devUrl = builder.Configuration["FrontendSettings:DevUrl"];
            var previewUrl = builder.Configuration["FrontendSettings:PreviewUrl"];

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactDev", policy =>
                {
                    policy.WithOrigins(devUrl)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });

                options.AddPolicy("AllowReactProd", policy =>
                {
                    policy.WithOrigins(previewUrl)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });
            builder.Services.AddSwaggerGen(c =>
            {
                // Definicja schematu bezpieczeñstwa JWT
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Wpisz 'Bearer {token}' aby uwierzytelniæ"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                        },
                        new string[] {}
                    }
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowReactDev");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapIdentityApi<IdentityUser>();

            app.Run();
        }
    }
}
