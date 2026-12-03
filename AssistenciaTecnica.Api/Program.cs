
using Api4.Controllers;
using AssistenciaApi;
using AssistenciaApi.Context;
using AssistenciaApi.Repository;
using AssistenciaApi.Repository.Interface;
using AssistenciaApi.Service;
using AssistenciaApi.Service.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Api4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)//
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!
                        )
                    ),

                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true
                };
            });

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<AssistenciaContext>(options => options.UseMySql(builder.Configuration.GetConnectionString("Banco"), ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Banco"))));

            builder.Services.AddSingleton<Conexao>();

            builder.Services.AddScoped<ServiceCliente>();

            builder.Services.AddScoped<ServiceOrdem>();

            builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

            builder.Services.AddScoped<IServicoRepository, ServicoRepository>();

            builder.Services.AddScoped<IClienteService, ServiceCliente>();

            builder.Services.AddScoped<IOrdemService, ServiceOrdem>();

            builder.Services.AddScoped<IFuncionarioService, FuncionarioService>();

            builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();

            builder.Services.AddScoped<TokenService>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Frontend", policy =>
                {
                    policy.WithOrigins("http://localhost:5500")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

        

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseCors("Frontend");

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
