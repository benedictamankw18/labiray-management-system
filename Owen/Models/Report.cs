using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Owen.Models
{
    [Serializable]
    public class Report
    {
        [Key]
        public int ReportId { get; set; }
        public int UserId { get; set; }
        public string Type { get; set; } // Quiz, Assignment, Course
        public string Data { get; set; } // JSON or serialized data
        public DateTime DateGenerated { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}