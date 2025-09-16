using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Owen.Models
{
    [Serializable]
    public class Assignment
    {
        [Key]
        public int AssignmentId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string FilePath { get; set; } // Optional PDF file attachment

        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }
        public virtual ICollection<AssignmentSubmission> Submissions { get; set; }
    }
}