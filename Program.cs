
using System.Globalization;
using Imis.Data.Models;
using Imis.Data.Models.Helpers;
using Imis.Services;
using Imis.Workers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
            builder.Services.AddScoped<ManagerService>();
            builder.Services.AddScoped<TemplateService>();
            builder.Services.AddScoped<RoleService>();

            // Workers
            builder.Services.AddHostedService<ExpiredAppointmentStatusWorker>();

            // Controllers
            builder.Services.AddControllers();

            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var errorMsg = string.Join(" | ", context.ModelState.Values
                            .SelectMany(x => x.Errors)
                            .Select(x => x.ErrorMessage));

                        var response = new ApiResponse<object>
                        {
                            Success = false,
                            Message = $"Validation Error: {errorMsg}",
                            Data = null
                        };

                        return new BadRequestObjectResult(response);
                    };
                });

            builder.Services.AddRouting(options =>
            {
                options.LowercaseUrls = true;
                options.LowercaseQueryStrings = true;
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();


    //        // TEST DO USUNIECIA
    //        builder.Services.Configure<Microsoft.AspNetCore.Authentication.BearerToken.BearerTokenOptions>(
    //IdentityConstants.BearerScheme,
    //options =>
    //{
    //    // Ustawiamy wygaœniêcie na 30 sekund do celów testowych
    //    options.BearerTokenExpiration = TimeSpan.FromSeconds(30);
    //});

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
                    Description = "Enter bearer token to authorize"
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
            app.MapGroup("/api").MapIdentityApi<IdentityUser>();

            app.Run();
        }
    }
}
