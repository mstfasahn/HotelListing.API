using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.Entities;

public class Hotel
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public double Rating { get; set; }
    public decimal AmountPerNight { get; set; }
    public int CountryId { get; set; }
    public Country? Country { get; set; }
}
