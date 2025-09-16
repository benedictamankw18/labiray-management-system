using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Owen.Models
{
    [Serializable]
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        public string RoleName { get; set; } // Admin, Teacher, Student

        public virtual ICollection<User> Users { get; set; }
    }
}