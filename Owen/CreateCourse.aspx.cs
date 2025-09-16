using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class CreateCourse : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadCourses();
                LoadTeachers();
            }
        }

        private void LoadCourses()
        {
            using (var context = new LMSDbContext())
            {
                var courses = context.Courses
                    .Select(c => new
                    {
                        c.CourseId,
                        c.Name,
                        c.Description,
                        c.EnrollmentCode,
                        c.TeacherId,
                        TeacherName = c.Teacher != null ? c.Teacher.Username : "Not Assigned",
                        StudentCount = c.Enrollments.Count()
                    })
                    .ToList();

                gvCourses.DataSource = courses;
                gvCourses.DataBind();

                // Show empty message if no courses
                pnlEmpty.Visible = courses.Count == 0;
            }
        }

        private void LoadTeachers()
        {
            using (var context = new LMSDbContext())
            {
                var teachers = context.Users.Where(u => u.RoleId == 2).ToList(); // RoleId 2 for Teacher
                ddlTeachers.DataSource = teachers;
                ddlTeachers.DataTextField = "Username";
                ddlTeachers.DataValueField = "UserId";
                ddlTeachers.DataBind();

                // Also load for the new course form
                ddlNewTeacher.DataSource = teachers;
                ddlNewTeacher.DataTextField = "Username";
                ddlNewTeacher.DataValueField = "UserId";
                ddlNewTeacher.DataBind();
            }
        }

        protected void gvCourses_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCourses.EditIndex = e.NewEditIndex;
            LoadCourses();

            // Load teachers dropdown in edit mode
            GridViewRow row = gvCourses.Rows[e.NewEditIndex];
            DropDownList ddlTeacher = (DropDownList)row.FindControl("ddlTeacher");
            if (ddlTeacher != null)
            {
                using (var context = new LMSDbContext())
                {
                    var teachers = context.Users.Where(u => u.RoleId == 2).ToList();
                    ddlTeacher.DataSource = teachers;
                    ddlTeacher.DataTextField = "Username";
                    ddlTeacher.DataValueField = "UserId";
                    ddlTeacher.DataBind();

                    // Set current teacher as selected
                    int courseId = Convert.ToInt32(gvCourses.DataKeys[e.NewEditIndex].Value);
                    var course = context.Courses.Find(courseId);
                    if (course != null && course.TeacherId != 0)
                    {
                        ddlTeacher.SelectedValue = course.TeacherId.ToString();
                    }
                    else
                    {
                        ddlTeacher.ClearSelection();
                    }
                }
            }
        }

        protected void gvCourses_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCourses.EditIndex = -1;
            LoadCourses();
        }

        protected void gvCourses_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvCourses.Rows[e.RowIndex];
            int courseId = Convert.ToInt32(gvCourses.DataKeys[e.RowIndex].Value);

            TextBox txtCourseName = (TextBox)row.FindControl("txtCourseName");
            TextBox txtDescription = (TextBox)row.FindControl("txtDescription");
            TextBox txtEnrollmentCode = (TextBox)row.FindControl("txtEnrollmentCode");
            DropDownList ddlTeacher = (DropDownList)row.FindControl("ddlTeacher");

            using (var context = new LMSDbContext())
            {
                var course = context.Courses.Find(courseId);
                if (course != null)
                {
                    course.Name = txtCourseName.Text.Trim();
                    course.Description = txtDescription.Text.Trim();
                    course.EnrollmentCode = txtEnrollmentCode.Text.Trim();

                    if (!string.IsNullOrEmpty(ddlTeacher.SelectedValue))
                    {
                        course.TeacherId = int.Parse(ddlTeacher.SelectedValue);
                    }
                    else
                    {
                        course.TeacherId = 0; // Default value when no teacher is assigned
                    }

                    context.SaveChanges();
                    ShowMessage("Course updated successfully!", "success");
                }
            }

            gvCourses.EditIndex = -1;
            LoadCourses();
        }

        protected void gvCourses_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int courseId = Convert.ToInt32(gvCourses.DataKeys[e.RowIndex].Value);
            DeleteCourse(courseId);
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewStudents")
            {
                int courseId = Convert.ToInt32(e.CommandArgument);
                Response.Redirect(string.Format("ViewCourseStudents.aspx?courseId={0}", courseId));
            }
        }

        private void DeleteCourse(int courseId)
        {
            using (var context = new LMSDbContext())
            {
                var course = context.Courses.Find(courseId);
                if (course != null)
                {
                    // Remove related data first to maintain referential integrity
                    var enrollments = context.Enrollments.Where(en => en.CourseId == courseId).ToList();
                    context.Enrollments.RemoveRange(enrollments);

                    var quizzes = context.Quizzes.Where(q => q.CourseId == courseId).ToList();
                    context.Quizzes.RemoveRange(quizzes);

                    var assignments = context.Assignments.Where(a => a.CourseId == courseId).ToList();
                    context.Assignments.RemoveRange(assignments);

                    var resources = context.Resources.Where(r => r.CourseId == courseId).ToList();
                    context.Resources.RemoveRange(resources);

                    // Remove the course
                    context.Courses.Remove(course);
                    context.SaveChanges();

                    ShowMessage("Course deleted successfully!", "success");
                    LoadCourses(); // Refresh the courses list
                }
            }
        }

        protected void btnAddNewCourse_Click(object sender, EventArgs e)
        {
            pnlAddForm.Visible = true;
            btnAddNewCourse.Visible = false;
        }

        protected void btnSaveNewCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewCourseName.Text))
            {
                ShowMessage("Please enter a course name.", "warning");
                return;
            }

            using (var context = new LMSDbContext())
            {
                var course = new Course
                {
                    Name = txtNewCourseName.Text.Trim(),
                    Description = txtNewDescription.Text.Trim(),
                    EnrollmentCode = Guid.NewGuid().ToString().Substring(0, 6),
                    TeacherId = !string.IsNullOrEmpty(ddlNewTeacher.SelectedValue) ? int.Parse(ddlNewTeacher.SelectedValue) : 0
                };

                context.Courses.Add(course);
                context.SaveChanges();

                ShowMessage("Course created successfully!", "success");

                // Clear form and hide it
                ClearNewCourseForm();
                pnlAddForm.Visible = false;
                btnAddNewCourse.Visible = true;

                LoadCourses(); // Refresh the courses list
            }
        }

        protected void btnCancelNewCourse_Click(object sender, EventArgs e)
        {
            ClearNewCourseForm();
            pnlAddForm.Visible = false;
            btnAddNewCourse.Visible = true;
        }

        private void ClearNewCourseForm()
        {
            txtNewCourseName.Text = "";
            txtNewDescription.Text = "";
            ddlNewTeacher.SelectedIndex = 0;
        }

        // Legacy methods for backward compatibility
        protected void btnCreateCourse_Click(object sender, EventArgs e)
        {
            // This method is kept for backward compatibility but is now replaced by the inline form
            if (!string.IsNullOrEmpty(txtCourseName.Text))
            {
                using (var context = new LMSDbContext())
                {
                    var course = new Course
                    {
                        Name = txtCourseName.Text.Trim(),
                        Description = txtDescription.Text.Trim(),
                        EnrollmentCode = Guid.NewGuid().ToString().Substring(0, 6),
                        TeacherId = int.Parse(ddlTeachers.SelectedValue)
                    };

                    context.Courses.Add(course);
                    context.SaveChanges();

                    lblMessage.Text = "Course created and assigned to teacher!";
                    ClearForm();
                    LoadCourses(); // Refresh the courses list
                }
            }
        }

        private void ClearForm()
        {
            txtCourseName.Text = "";
            txtDescription.Text = "";
        }

        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
            pnlMessage.CssClass = string.Format("alert alert-{0}", type);
        }
    }
}