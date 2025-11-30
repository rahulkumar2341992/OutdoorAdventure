using Microsoft.AspNetCore.Mvc;
using OutdoorAdventure.Application.Abstractions;
using OutdoorAdventure.Application.DTOs;
using OutdoorAdventure.Domain.Entities;
using OutdoorAdventure.Domain.Enums;
using OutdoorAdventure.Domain.Policies;
using OutdoorAdventure.Domain.ValueObjects;

namespace OutdoorAdventure.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsController : ControllerBase
    {
        private readonly IUserRepository _users;
        private readonly IBookingRepository _bookings;
        private readonly IWeatherService _weather;
        private readonly IWeatherPolicy _policy;

        public BookingsController(
            IUserRepository users,
            IBookingRepository bookings,
            IWeatherService weather,
            IWeatherPolicy policy)
        {
            _users = users; _bookings = bookings; _weather = weather; _policy = policy;
        }

        [HttpPost]
        public async Task<ActionResult<CreateBookingResponse>> Create(CreateBookingRequest req, CancellationToken ct)
        {
            // Validate user
            var user = await _users.GetAsync(req.UserId, ct);
            if (user is null) return NotFound("User not found.");

            // Optional: require X-User-Id header to match (dummy auth)
            if (Request.Headers.TryGetValue("X-User-Id", out var hdr)
                && Guid.TryParse(hdr.ToString(), out var hdrId)
                && hdrId != req.UserId)
            {
                return Unauthorized("X-User-Id does not match request user.");
            }

            var loc = new Location(req.Latitude, req.Longitude);
            var booking = new Booking(req.UserId, req.Date, loc);

            // Weather check
            var snapshot = await _weather.GetSnapshotAsync(req.Date, req.Latitude, req.Longitude, ct);
            if (_policy.IsGood(snapshot, out var reason))
            {
                booking.Confirm();
                await _bookings.AddAsync(booking, ct);
                return Ok(new CreateBookingResponse(booking.Id, BookingStatus.Confirmed.ToString(), null));
            }
            else
            {
                booking.Reject(reason ?? "Weather not suitable.");
                await _bookings.AddAsync(booking, ct);
                return UnprocessableEntity(new CreateBookingResponse(booking.Id, BookingStatus.Rejected.ToString(), booking.RejectionReason));
            }
        }
    }
}
