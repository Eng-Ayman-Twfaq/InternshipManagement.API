using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternshipManagement.API.Data.Entities
{
    [Table("Users")]
    public class AppUser
    {
        public AppUser()
        {
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        [Required]
        [MaxLength(50)]
        public string Role { get; set; } // Student, Teacher, Supervisor, Admin

        [MaxLength(50)]
        public string Department { get; set; }

        [MaxLength(100)]
        public string University { get; set; }

        [MaxLength(100)]
        public string Major { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(10)]
        public string Gender { get; set; } // Male, Female

        [MaxLength(500)]
        public string Address { get; set; }

        [MaxLength(255)]
        public string ProfilePicture { get; set; }

        public bool IsActive { get; set; } = true;

        public bool EmailVerified { get; set; } = false;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? LastLoginAt { get; set; }

        // Navigation Properties
        public virtual Student Student { get; set; }
        public virtual Teacher Teacher { get; set; }
        public virtual Supervisor Supervisor { get; set; }

        // Collections
        public virtual ICollection<Internship> CreatedInternships { get; set; }
        public virtual ICollection<Internship> SupervisedInternships { get; set; }
        public virtual ICollection<Evaluation> Evaluations { get; set; }
        public virtual ICollection<Report> Reports { get; set; }
        public virtual ICollection<TaskItem> CreatedTasks { get; set; }
        public virtual ICollection<TaskItem> AssignedTasks { get; set; }
        public virtual ICollection<SiteVisit> SiteVisits { get; set; }
        public virtual ICollection<Message> SentMessages { get; set; }
        public virtual ICollection<Message> ReceivedMessages { get; set; }

        // Methods
        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        public void UpdateLastLogin()
        {
            LastLoginAt = DateTime.UtcNow;
        }

        public void MarkAsUpdated()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }

    // الكيانات المتخصصة لكل نوع مستخدم
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [MaxLength(20)]
        public string StudentId { get; set; }

        public int? AcademicYear { get; set; }

        [MaxLength(50)]
        public string AcademicStatus { get; set; } // Active, Graduated, Suspended

        public decimal? GPA { get; set; }

        [MaxLength(500)]
        public string Skills { get; set; }

        [MaxLength(500)]
        public string Interests { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }
        public virtual ICollection<Internship> Internships { get; set; }
    }

    public class Teacher
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [MaxLength(50)]
        public string EmployeeId { get; set; }

        [MaxLength(100)]
        public string AcademicRank { get; set; } // Professor, Associate Professor, etc.

        [MaxLength(500)]
        public string Specialization { get; set; }

        public int? YearsOfExperience { get; set; }

        [MaxLength(500)]
        public string ResearchInterests { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }
        public virtual ICollection<Internship> SupervisedInternships { get; set; }
    }

    public class Supervisor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [MaxLength(50)]
        public string EmployeeId { get; set; }

        [MaxLength(100)]
        public string Position { get; set; }

        [MaxLength(100)]
        public string Department { get; set; }

        [MaxLength(500)]
        public string Expertise { get; set; }

        public int? YearsOfExperience { get; set; }

        [MaxLength(500)]
        public string ProfessionalBackground { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual AppUser User { get; set; }
        public virtual ICollection<Internship> SupervisedInternships { get; set; }
        public virtual ICollection<SiteVisit> SiteVisits { get; set; }
    }
}