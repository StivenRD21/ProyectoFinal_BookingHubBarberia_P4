namespace BookingHub.Application.Persistence;

public interface IBookingHubContextFactory
{
    IBookingHubContext CreateDbContext();
    Task<IBookingHubContext> CreateDbContextAsync(CancellationToken cancellationToken = default);
}
