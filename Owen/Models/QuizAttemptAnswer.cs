using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Owen.Models
{
    [Serializable]
    public class QuizAttemptAnswer
    {
        [Key]
        public int AnswerId { get; set; }
        public int AttemptId { get; set; }
        public int QuestionId { get; set; }
        public string UserAnswer { get; set; } // A, B, C, D, or null if not answered
        public string CorrectAnswer { get; set; } // A, B, C, D

        [ForeignKey("AttemptId")]
        public virtual QuizAttempt QuizAttempt { get; set; }
        [ForeignKey("QuestionId")]
        public virtual Question Question { get; set; }
    }
}