using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity;
using Owen.Models;

namespace Owen
{
    public partial class EnrollCourse : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadEnrolledCourses();
            }
        }

        private void LoadEnrolledCourses()
        {
            int studentId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var enrollments = context.Enrollments
                    .Where(e => e.StudentId == studentId)
                    .Include("Course")
                    .Select(e => e.Course)
                    .ToList();
                gvEnrolledCourses.DataSource = enrollments;
                gvEnrolledCourses.DataBind();
            }
        }

        protected void btnEnroll_Click(object sender, EventArgs e)
        {
            string code = txtEnrollmentCode.Text.Trim();
            int studentId = (int)Session["UserId"];

            using (var context = new LMSDbContext())
            {
                var course = context.Courses.FirstOrDefault(c => c.EnrollmentCode == code);
                if (course != null)
                {
                    // Check if already enrolled
                    var existing = context.Enrollments.FirstOrDefault(en => en.CourseId == course.CourseId && en.StudentId == studentId);
                    if (existing == null)
                    {
                        var enrollment = new Enrollment
                        {
                            CourseId = course.CourseId,
                            StudentId = studentId,
                            DateEnrolled = DateTime.Now
                        };
                        context.Enrollments.Add(enrollment);
                        context.SaveChanges();
                        lblMessage.Text = "Enrolled successfully!";
                        LoadEnrolledCourses();
                    }
                    else
                    {
                        lblMessage.Text = "Already enrolled in this course.";
                    }
                }
                else
                {
                    lblMessage.Text = "Invalid enrollment code.";
                }
            }
        }
    }
}