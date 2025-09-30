using System.ComponentModel.DataAnnotations;

namespace SunRiseAcademy.Model
{
    public class Students
    {
        [Key]
        public int studentId { get; set; }
        [Required]
        public string studentUserName { get; set; }
        [Required]
        public string studentPassword { get; set; } = string.Empty;
        public string Role { get; set; }
    }
}
