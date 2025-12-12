using System.ComponentModel.DataAnnotations;

namespace HotelListing.Api.DTOs.Auth
{
    public class RegisterUserDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, Length(6,25,ErrorMessage = "25 karakterden uzun bir þifre girmeyiniz!")]
        public string Password { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = "Guest";


    }
}