using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using TurfBooking.BLL.Interfaces;
using TurfBooking.BLL.Services;
using TurfBooking.DAL.Models;

namespace TurfBooking.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBll(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IOwnerService, OwnerService>();
        services.AddScoped<ICustomerService, CustomerService>();
        return services;
    }
}
