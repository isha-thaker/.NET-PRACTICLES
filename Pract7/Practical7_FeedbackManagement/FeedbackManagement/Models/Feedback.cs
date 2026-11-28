using System.ComponentModel.DataAnnotations;

namespace FeedbackManagement.Models
{
    public class Feedback
    {
        [Required(ErrorMessage = "Please enter your name")]
        [Display(Name = "Student Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter your enrollment number")]
        [Display(Name = "Enrollment Number")]
        public string EnrollmentNumber { get; set; }

        [Required(ErrorMessage = "Please enter your department")]
        public string Department { get; set; }

        [Required(ErrorMessage = "Please select your semester")]
        public string Semester { get; set; }

        [Required(ErrorMessage = "Please enter the subject")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Please enter the teacher name")]
        [Display(Name = "Teacher Name")]
        public string TeacherName { get; set; }

        [Required(ErrorMessage = "Please select a rating")]
        public string Rating { get; set; }

        [Required(ErrorMessage = "Please enter your comments")]
        public string Comments { get; set; }
    }
}
