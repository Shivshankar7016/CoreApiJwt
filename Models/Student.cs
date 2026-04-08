using System.ComponentModel.DataAnnotations;

namespace JwtApiNetCore.Api.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Age { get; set; }

    [Required]
    public string Course { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
}
