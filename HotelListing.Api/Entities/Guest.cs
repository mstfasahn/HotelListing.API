using System.ComponentModel.DataAnnotations.Schema;

namespace HotelListing.Api.Entities
{
    public class Guest
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }

        public Booking? Booking { get; set; }
        public required int BookingId { get; set; }

        [NotMapped]
        public string FullName => $"{Name} {LastName}";

    }
}
