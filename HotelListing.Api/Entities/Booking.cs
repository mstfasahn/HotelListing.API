namespace HotelListing.Api.Entities
{
    public class Booking
    {
        public int Id { get; set; }


        public required string UserId { get; set; }
        public required int HotelId { get; set; }
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
        public DateTime BookedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
        public int? UpdatedByAdmin { get; set; }
        public int GuestsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = BookingStatus.Pending;

        public ApplicationUser? User { get; set; }
        public Hotel? Hotel { get; set; }
        public ICollection<Guest>? Guests { get; set; } = [];
        public HotelAdmin? HotelAdmin { get; set; }

    }
}
