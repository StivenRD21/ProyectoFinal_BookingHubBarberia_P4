using BookingHub.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingHub.Infrastructure.Data;

internal sealed class BookingHubContextFactory(IDbContextFactory<BookingHubContext> factory)
    : IBookingHubContextFactory
{
    public IBookingHubContext CreateDbContext() => factory.CreateDbContext();

    public async Task<IBookingHubContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
        await factory.CreateDbContextAsync(cancellationToken);
}
