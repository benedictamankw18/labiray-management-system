using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Owen.Models
{
    [Serializable]
    public class QuizAttempt
    {
        [Key]
        public int AttemptId { get; set; }
        public int QuizId { get; set; }
        public int StudentId { get; set; }
        public decimal Score { get; set; }
        public DateTime DateAttempted { get; set; }

        [ForeignKey("QuizId")]
        public virtual Quiz Quiz { get; set; }
        [ForeignKey("StudentId")]
        public virtual User Student { get; set; }
    }
}