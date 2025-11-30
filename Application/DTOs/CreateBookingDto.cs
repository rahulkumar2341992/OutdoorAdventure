namespace OutdoorAdventure.Application.DTOs
{
    public record CreateBookingRequest(
    Guid UserId,
    DateOnly Date,
    double Latitude,
    double Longitude
);

    public record CreateBookingResponse(
        Guid BookingId,
        string Status,
        string? Reason
    );
}
