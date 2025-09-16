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
    public partial class TeacherReports : System.Web.UI.Page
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
                ddlCourses.DataSource = courses;
                ddlCourses.DataTextField = "Name";
                ddlCourses.DataValueField = "CourseId";
                ddlCourses.DataBind();
                ddlCourses.Items.Insert(0, new ListItem("-- Select Course --", "0"));
            }
        }

        protected void ddlCourses_SelectedIndexChanged(object sender, EventArgs e)
        {
            int courseId = int.Parse(ddlCourses.SelectedValue);
            if (courseId > 0)
            {
                LoadReport(courseId);
            }
            else
            {
                reportContainer.Visible = false;
            }
        }

        private void LoadReport(int courseId)
        {
            using (var context = new LMSDbContext())
            {
                // Enrolled students
                var students = context.Enrollments
                    .Where(e => e.CourseId == courseId)
                    .Include("Student")
                    .Select(e => e.Student)
                    .ToList();

                gvStudents.DataSource = students;
                gvStudents.DataBind();

                // Quiz attempts
                var quizAttempts = context.QuizAttempts
                    .Where(qa => qa.Quiz.CourseId == courseId)
                    .Include("Quiz")
                    .Include("Student")
                    .Select(qa => new
                    {
                        StudentName = qa.Student.Username,
                        QuizTitle = qa.Quiz.Title,
                        qa.Score,
                        qa.DateAttempted
                    })
                    .ToList();

                gvQuizAttempts.DataSource = quizAttempts;
                gvQuizAttempts.DataBind();

                // Assignment submissions
                var submissions = context.AssignmentSubmissions
                    .Where(s => s.Assignment.CourseId == courseId)
                    .Include("Assignment")
                    .Include("Student")
                    .Select(s => new
                    {
                        StudentName = s.Student.Username,
                        AssignmentTitle = s.Assignment.Title,
                        s.Score,
                        s.DateSubmitted,
                        s.FilePath
                    })
                    .ToList();

                gvSubmissions.DataSource = submissions;
                gvSubmissions.DataBind();

                reportContainer.Visible = true;
            }
        }
    }
}