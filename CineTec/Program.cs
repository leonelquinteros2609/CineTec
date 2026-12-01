using CineTec.Api.Filters;
using CineTec.Api.Responses;
using CineTec.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using CineTec.Infrastructure.Data;
using CineTec.Infrastructure.Repositories;
using CineTec.Services;
using CineTec.Services.Mappings;
using CineTec.Services.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using CineTec.Services.Interfaces;
using CineTec.Services.Services;
using CineTec.Core.CustomEntities;
using CineTec.Core.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Reflection;
using System.Security.Claims;
using System.Text;

namespace CineTec.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            #region Configuración de PasswordOptions

            builder.Services.Configure<PasswordOptions>(
                builder.Configuration.GetSection("PasswordOptions"));

            builder.Services.AddSingleton<IPasswordService, PasswordService>();

            #endregion

            #region Configuración JWT

            var secretKey = builder.Configuration["Authentication:SecretKey"];
            var issuer = builder.Configuration["Authentication:Issuer"];
            var audience = builder.Configuration["Authentication:Audience"];

            if (string.IsNullOrWhiteSpace(secretKey) ||
                Encoding.UTF8.GetByteCount(secretKey) < 32)
            {
                throw new InvalidOperationException(
                    "La clave JWT no está configurada correctamente.");
            }

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "Falta configurar Issuer o Audience.");
            }

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = issuer,
                        ValidAudience = audience,

                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(secretKey)
                        ),

                        NameClaimType = ClaimTypes.Name,
                        RoleClaimType = ClaimTypes.Role,

                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
            });

            builder.Services.AddAuthorization();

            #endregion

            #region Configurar la BD MySql
            var connectionString = builder.Configuration.GetConnectionString("ConnectionMySql");
            builder.Services.AddDbContext<CineTecContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
            #endregion

            #region Inyección de Dependencias
            // Repositorios (Capa Infrastructure)
            builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            builder.Services.AddScoped<IPeliculaRepository, PeliculaRepository>();
            builder.Services.AddScoped<IFuncionRepository, FuncionRepository>();
            // Unit of Work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            // Dapper
            builder.Services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();
            builder.Services.AddScoped<IDapperContext, DapperContext>();
            // Servicio de reservas con Dapper
            builder.Services.AddScoped<IReservaService, ReservaService>();

            // Servicios (Capa Services)
            builder.Services.AddScoped<IUsuarioService, UsuarioService>();
            builder.Services.AddScoped<IPeliculaService, PeliculaService>();
            builder.Services.AddScoped<IFuncionService, FuncionService>();
            #endregion

            #region AutoMapper y FluentValidation
            builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
            builder.Services.AddValidatorsFromAssemblyContaining<UsuarioDtoValidator>();
            #endregion

            // Add services to the container.
            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<GlobalExceptionFilter>();
            }).ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = string.Join(" ", context.ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));

                    return new BadRequestObjectResult(ApiResponse<object>.Fail(
                        string.IsNullOrWhiteSpace(errors) ? "Datos de entrada inválidos." : errors));
                };
            });

            // OpenAPI y Swagger (Swashbuckle)
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "CineTec API",
                    Version = "v1",
                    Description = "API REST para la gestión de cartelera, funciones, mapa de butacas y reservas de CineTec (CU-01 a CU-09)."
                });

                var bearerScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Autenticación JWT usando esquema Bearer. Ingrese únicamente el token generado por POST /api/auth/login.",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                };

                options.AddSecurityDefinition("Bearer", bearerScheme);
                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
                });

                var apiXml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var apiXmlPath = Path.Combine(AppContext.BaseDirectory, apiXml);
                if (File.Exists(apiXmlPath))
                    options.IncludeXmlComments(apiXmlPath, includeControllerXmlComments: true);

                var coreXml = "CineTec.Core.xml";
                var coreXmlPath = Path.Combine(AppContext.BaseDirectory, coreXml);
                if (File.Exists(coreXmlPath))
                    options.IncludeXmlComments(coreXmlPath);
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            // Swagger y OpenAPI disponibles en desarrollo y despliegue (Azure)
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "CineTec API v1");
                options.RoutePrefix = "swagger";
                options.DocumentTitle = "CineTec API - Swagger UI";
                options.DisplayRequestDuration();
            });

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}