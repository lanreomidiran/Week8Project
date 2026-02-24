using System.ComponentModel.DataAnnotations;
using Week8Project.Models;

namespace Week8Project.Models
{
    public class Student
    {
        public static dynamic CourseOptions { get; internal set; }
        [Required(ErrorMessage ="Id is required")]
        public int Id { get; set; }
        [Required(ErrorMessage ="FullName is required")]
        public string FullName { get; set; }
        [Required(ErrorMessage ="Email is required")]
        public string Email { get; set; }
        [Required(ErrorMessage ="DateOfBirth is required")]
        public DateTime DateOfBirth { get; set; }
        
    }
}
public class Course
{
    [Required(ErrorMessage="Id is required")]
    public int Id { get; set; }
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; }
    public static List<string> CourseOptions => new()
{
    "Yoruba", "Hausa", "Igbo", "English"
    };

    [Required(ErrorMessage = "CreditUnit is required")]
    public int CreditUnit {  get; set; }
}
public class Enrollment
{
    [Required(ErrorMessage = "Id is required")]
    public int Id { get; set; }
    [Required(ErrorMessage = "Student Id is required")]
    public int StudentId { get; set; }
    [Required(ErrorMessage = "Course Id is required")]
    public int CourseId { get; set; }
    [Required(ErrorMessage = "EnrollmentDate is required")]
    public DateTime EnrollmentDate { get; set; }
    public object Student { get; internal set; }
    public object Course { get; internal set; }
}


