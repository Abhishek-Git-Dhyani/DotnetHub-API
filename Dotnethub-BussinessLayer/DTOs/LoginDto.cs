using System.ComponentModel.DataAnnotations;

namespace Dotnethub_BussinessLayer.DTOs
{
    public class LoginDto
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
