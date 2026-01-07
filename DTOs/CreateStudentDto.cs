using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

public class CreateStudentDto
{
    [Required]
    public string Name {get;set;}

    [Required]
    [EmailAddress]
    public string Email {get;set;}

    [Range(0.0,4.0)]
    public double CGPA {get;set;}
}

// Client থেকে data নেওয়ার জন্য
// Validation attribute যুক্ত