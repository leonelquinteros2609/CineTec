using CineTec.Core.Interfaces;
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

            builder.Services.AddSingleton<IPasswordService, PasswordService>();
            #endregion

            // Add services to the container.
            builder.Services.AddControllers();

            // OpenAPI
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}