using System.ComponentModel.DataAnnotations;

namespace StudentManagement.DTOs;

public class StudentDto
{
    [Required, StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Course { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }
}
