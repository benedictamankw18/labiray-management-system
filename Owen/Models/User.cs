using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Owen.Models
{
    [Serializable]
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public int RoleId { get; set; }

        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }
        public virtual ICollection<Course> Courses { get; set; } // For teachers
        public virtual ICollection<Enrollment> Enrollments { get; set; } // For students
        public virtual ICollection<QuizAttempt> QuizAttempts { get; set; }
        public virtual ICollection<AssignmentSubmission> AssignmentSubmissions { get; set; }
        public virtual ICollection<Resource> Resources { get; set; }
        public virtual ICollection<Report> Reports { get; set; }
    }
}