using System;

namespace InternshipManagement.API.DTOs.Responses
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string PhoneNumber { get; set; }
        public string Role { get; set; }
        public string Department { get; set; }
        public string University { get; set; }
        public string Major { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string ProfilePicture { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }

    public class StudentProfileDto : UserDto
    {
        public string StudentId { get; set; }
        public int? AcademicYear { get; set; }
        public string AcademicStatus { get; set; }
        public decimal? GPA { get; set; }
        public string Skills { get; set; }
        public string Interests { get; set; }
    }

    public class TeacherProfileDto : UserDto
    {
        public string EmployeeId { get; set; }
        public string AcademicRank { get; set; }
        public string Specialization { get; set; }
        public int? YearsOfExperience { get; set; }
        public string ResearchInterests { get; set; }
    }

    public class SupervisorProfileDto : UserDto
    {
        public string EmployeeId { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public string Expertise { get; set; }
        public int? YearsOfExperience { get; set; }
        public string ProfessionalBackground { get; set; }
    }

    public class UserUpdateDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Department { get; set; }
        public string University { get; set; }
        public string Major { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string ProfilePicture { get; set; }
    }
}