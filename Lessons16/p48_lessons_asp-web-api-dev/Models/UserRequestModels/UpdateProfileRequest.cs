using System.ComponentModel.DataAnnotations;

namespace p48_lessons_asp.Models.UserRequestModels;

public class UpdateProfileRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    public DateTime BirthdayDate { get; set; }
}
