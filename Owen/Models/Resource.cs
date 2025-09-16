using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Owen.Models
{
    [Serializable]
    public class Resource
    {
        [Key]
        public int ResourceId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string FilePath { get; set; }
        public string ResourceType { get; set; } // PDF, DOC, Image, Video
        public int UploadedBy { get; set; } // TeacherId

        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }
        [ForeignKey("UploadedBy")]
        public virtual User Uploader { get; set; }
    }
}