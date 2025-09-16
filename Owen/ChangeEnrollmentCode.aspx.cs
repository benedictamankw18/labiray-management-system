using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class ChangeEnrollmentCode : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Teacher")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadCourses();
            }
        }

        private void LoadCourses()
        {
            int teacherId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var courses = context.Courses.Where(c => c.TeacherId == teacherId).ToList();
                gvCourses.DataSource = courses;
                gvCourses.DataBind();
            }
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ChangeCode")
            {
                int courseId = Convert.ToInt32(e.CommandArgument);
                using (var context = new LMSDbContext())
                {
                    var course = context.Courses.Find(courseId);
                    if (course != null)
                    {
                        course.EnrollmentCode = Guid.NewGuid().ToString().Substring(0, 6);
                        context.SaveChanges();
                        lblMessage.Text = "Enrollment code updated!";
                        LoadCourses();
                    }
                }
            }
        }
    }
}