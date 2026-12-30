using BarberBooking.Domain.Barbers;
using BarberBooking.Domain.Entities;
using BarberBooking.Domain.Services;
using BarberBooking.Domain.Shops;
using BarberBooking.Domain.ValueObjects;
using BarberBooking.Infrastructure.Identity;
using BarberBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace BarberBooking.IntegrationTests;

public sealed class BookingOverlapTests(TestAppFactory factory) : IClassFixture<TestAppFactory>
{
    [Fact]
    public async Task PostgreSqlRejectsPartiallyOverlappingConfirmedAppointmentsForSameBarber()
    {
        var shop = new Shop(Guid.NewGuid(), "Overlap Test", $"overlap-{Guid.NewGuid():N}");
        var barber = new Barber(shop.Id, "Test Barber", null);
        var service = new Service(shop.Id, "Haircut", 30, Money.From(350));
        var firstCustomer = new ApplicationUser { Id = Guid.NewGuid() };
        var secondCustomer = new ApplicationUser { Id = Guid.NewGuid() };
        var now = new DateTimeOffset(2030, 1, 1, 8, 0, 0, TimeSpan.Zero);
        var start = now.AddHours(1);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.AddRange(shop, barber, service, firstCustomer, secondCustomer);
            await db.SaveChangesAsync();

            db.Appointments.Add(Appointment.Create(shop.Id, barber.Id, service.Id,
                firstCustomer.Id, start, service.DurationMinutes, service.Price.Amount, now));
            await db.SaveChangesAsync();
        }

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Appointments.Add(Appointment.Create(shop.Id, barber.Id, service.Id,
                secondCustomer.Id, start.AddMinutes(15), service.DurationMinutes, service.Price.Amount, now));

            var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
            var postgres = Assert.IsType<PostgresException>(error.InnerException);
            Assert.Equal(PostgresErrorCodes.ExclusionViolation, postgres.SqlState);
            Assert.Equal("appointments_no_overlap", postgres.ConstraintName);
        }
    }
}
