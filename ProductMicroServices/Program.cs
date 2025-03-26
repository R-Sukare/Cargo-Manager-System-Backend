//using CargoManager.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProductMicroServices.Models;
using ProductMicroServices.Repository;
using System;
using System.ComponentModel;
using System.Text;
using System.Text.Json.Serialization;

namespace ProductMicroServices
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            //builder.Services.AddScoped<IEmployee, EmployeeRepository>();
            //builder.Services.AddScoped<IAdministrator, AdministratorRepository>();
            //builder.Services.AddScoped<ICargoDetails, CargoDetailsRepository>();
            //builder.Services.AddScoped<ICargoOrder, CargoOrderRepository>();
            //builder.Services.AddScoped<ICargoType, CargoTypeRepository>();
            //builder.Services.AddScoped<ICity, CityRepository>();
            //builder.Services.AddScoped<ICustomer, CustomerRepository>();
            //builder.Services.AddScoped<IGatePass, GatePassRepository>();
            builder.Services.AddScoped<IProduct, ProductRepository>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy", opt =>
                {
                    opt.AllowAnyHeader();
                    opt.AllowAnyMethod(); opt.AllowAnyOrigin();
                });
            });
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

            builder.Services.AddControllers();
            // Learn more about configuring S  wagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(opt =>
            {
                opt.SwaggerDoc("v1", new OpenApiInfo { Title = "MyAPI", Version = "v1" });
                opt.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "Jwt",
                    Scheme = "bearer"
                });

                opt.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] { }
                    }
                });
            }); builder.Services.AddDbContext<CargoManagerDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("myconn")));
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
               .AddJwtBearer(options =>
               {
                   options.TokenValidationParameters = new TokenValidationParameters
                   {
                       ValidateIssuer = true,
                       ValidateAudience = true,
                       ValidateLifetime = true,
                       ValidateIssuerSigningKey = true,
                       ValidIssuer = "https://localhost:7237",
                       // ValidIssuer = builder.Configuration["JWT:issuer"],
                       ValidAudience = "https://localhost:7237",
                       // ValidateAudience = builder.Configuration["JWT:audience"],
                       IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Thisismysecretkeyforjwtapplicationindotnet8"))
                   };
               });
            builder.Services.AddAuthorization();
            var app = builder.Build();
            app.UseCors("MyPolicy");

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}