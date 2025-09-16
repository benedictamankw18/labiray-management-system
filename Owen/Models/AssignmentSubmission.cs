using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Owen.Models
{
    [Serializable]
    public class AssignmentSubmission
    {
        [Key]
        public int SubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public string FilePath { get; set; }
        public int? Score { get; set; }
        public DateTime DateSubmitted { get; set; }

        [ForeignKey("AssignmentId")]
        public virtual Assignment Assignment { get; set; }
        [ForeignKey("StudentId")]
        public virtual User Student { get; set; }
    }
}