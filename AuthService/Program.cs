using Application.Features.Users;
using Application.Mappers.Profiles;
using Application.Services.Abstraction;
using Application.Services.Realization;
using FluentValidation;
using Infrastructure.Ioc;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddValidatorsFromAssembly(typeof(IValidationService).Assembly);
            builder.Services.AddScoped<IValidationService, ValidationService>();
            builder.Services.AddScoped<IPasswordHasher, Argon2>();
            builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);
            builder.Services.AddMediatR(x => x.RegisterServicesFromAssembly(typeof(UserDTO).Assembly));

            var app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
