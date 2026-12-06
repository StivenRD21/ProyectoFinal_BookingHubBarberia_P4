using BookingHub.Application.Persistence;
using BookingHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookingHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContextFactory<BookingHubContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddSingleton<IBookingHubContextFactory, BookingHubContextFactory>();

        return services;
    }
}
