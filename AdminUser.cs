using System.ComponentModel.DataAnnotations;
using VISApp.Models;

namespace VISApp.Models
{
    public class AdminUser
    {
        [Required]
        public string EmailId { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
