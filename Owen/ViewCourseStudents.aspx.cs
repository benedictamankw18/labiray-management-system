using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class ViewCourseStudents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (Session["Role"].ToString() != "Teacher")
            {
                ShowMessage("Access denied. Only teachers can view course students.", "alert-danger");
                return;
            }

            if (!IsPostBack)
            {
                int courseId;
                if (int.TryParse(Request.QueryString["courseId"], out courseId))
                {
                    LoadCourseInformation(courseId);
                    LoadEnrolledStudents(courseId);
                }
                else
                {
                    ShowMessage("Invalid course ID.", "alert-danger");
                }
            }
        }

        private void LoadCourseInformation(int courseId)
        {
            try
            {
                int teacherId = (int)Session["UserId"];

                using (var context = new LMSDbContext())
                {
                    var course = context.Courses
                        .Include("Teacher")
                        .FirstOrDefault(c => c.CourseId == courseId && c.TeacherId == teacherId);

                    if (course != null)
                    {
                        lblCourseTitle.Text = course.Name;
                        lblCourseName.Text = course.Name;
                        lblTeacherName.Text = course.Teacher != null ? course.Teacher.Username : "Not Assigned";
                        lblCourseDescription.Text = course.Description ?? "No description available";
                        lblEnrollmentCode.Text = course.EnrollmentCode ?? "Not set";

                        // Get student count
                        int studentCount = context.Enrollments.Count(en => en.CourseId == courseId);
                        lblTotalStudents.Text = studentCount.ToString();
                    }
                    else
                    {
                        ShowMessage("Course not found or you don't have permission to view it.", "alert-danger");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading course information: " + ex.Message, "alert-danger");
            }
        }

        private void LoadEnrolledStudents(int courseId)
        {
            try
            {
                int teacherId = (int)Session["UserId"];

                using (var context = new LMSDbContext())
                {
                    // First verify the teacher owns this course
                    var course = context.Courses.FirstOrDefault(c => c.CourseId == courseId && c.TeacherId == teacherId);
                    if (course == null)
                    {
                        ShowMessage("You don't have permission to view students for this course.", "alert-danger");
                        return;
                    }

                    var enrolledStudents = context.Enrollments
                        .Where(en => en.CourseId == courseId)
                        .Select(en => new
                        {
                            en.EnrollmentId,
                            StudentName = en.Student.Username,
                            Username = en.Student.Username,
                            Email = en.Student.Email,
                            DateEnrolled = en.DateEnrolled
                        })
                        .ToList();

                    if (enrolledStudents.Count == 0)
                    {
                        pnlEmpty.Visible = true;
                        gvStudents.Visible = false;
                    }
                    else
                    {
                        pnlEmpty.Visible = false;
                        gvStudents.Visible = true;
                        gvStudents.DataSource = enrolledStudents;
                        gvStudents.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading enrolled students: " + ex.Message, "alert-danger");
                pnlEmpty.Visible = true;
                gvStudents.Visible = false;
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("TeacherDashboard.aspx");
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = "alert " + cssClass;
            pnlMessage.Visible = true;
        }
    }
}