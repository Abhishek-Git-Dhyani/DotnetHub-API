namespace Dotnethub_BussinessLayer.DTOs
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Gmail { get; set; }
        [Required]
        [MinLength(10)]
        [MaxLength(20)]
        public string Username { get; set; }
        [Required]
        [MinLength(8)]
        [MaxLength(20)]
        public string Password { get; set; }
        [Required]
        [Compare(nameof(Password), ErrorMessage = "Password did not matched")]
        public string ConfirmPassword { get; set; }
    }
}
