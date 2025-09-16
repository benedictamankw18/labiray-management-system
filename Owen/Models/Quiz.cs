using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Owen.Models
{
    [Serializable]
    [Table("Quizzes")]
    public class Quiz
    {
        [Key]
        public int QuizId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }

        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }
        public virtual ICollection<Question> Questions { get; set; }
        public virtual ICollection<QuizAttempt> QuizAttempts { get; set; }
    }
}