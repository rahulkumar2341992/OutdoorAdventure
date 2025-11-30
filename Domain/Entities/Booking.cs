using OutdoorAdventure.Domain.Enums;
using OutdoorAdventure.Domain.ValueObjects;

namespace OutdoorAdventure.Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public Guid UserId { get; private set; }
        public DateOnly Date { get; private set; }
        public Location Location { get; private set; }
        public BookingStatus Status { get; private set; }
        public string? RejectionReason { get; private set; }

        private Booking() { }
        public Booking(Guid userId, DateOnly date, Location loc)
        {
            UserId = userId;
            Date = date;
            Location = loc;
            Status = BookingStatus.Pending;
        }

        public void Confirm() => Status = BookingStatus.Confirmed;
        public void Reject(string reason)
        {
            Status = BookingStatus.Rejected;
            RejectionReason = reason;
        }
    }
}
