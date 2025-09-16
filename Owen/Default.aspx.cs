using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadDashboard();
                LoadStatistics();
            }
        }

        private void LoadDashboard()
        {
            string userRole = Session["Role"] != null ? Session["Role"].ToString() : null;
            string username = Session["Username"] != null ? Session["Username"].ToString() : "User";

            // Set welcome message
            lblWelcomeMessage.Text = string.Format("Hello {0}! Here's your personalized dashboard.", username);

            // Show appropriate dashboard based on role
            switch (userRole)
            {
                case "Admin":
                    pnlAdminDashboard.Visible = true;
                    pnlTeacherDashboard.Visible = false;
                    pnlStudentDashboard.Visible = false;
                    StatsAdmin.Visible = true;
                    break;
                case "Teacher":
                    pnlAdminDashboard.Visible = false;
                    pnlTeacherDashboard.Visible = true;
                    pnlStudentDashboard.Visible = false;
                    StatsAdmin.Visible = false;
                    break;
                case "Student":
                    pnlAdminDashboard.Visible = false;
                    pnlTeacherDashboard.Visible = false;
                    pnlStudentDashboard.Visible = true;
                    StatsAdmin.Visible = false;
                    break;
                default:
                    // Hide all dashboards if role is not recognized
                    pnlAdminDashboard.Visible = false;
                    pnlTeacherDashboard.Visible = false;
                    pnlStudentDashboard.Visible = false;
                    StatsAdmin.Visible = false;
                    break;
            }
        }

        private void LoadStatistics()
        {
            try
            {
                using (var context = new LMSDbContext())
                {
                    // Load basic statistics
                    lblTotalUsers.Text = context.Users.Count().ToString();
                    lblTotalCourses.Text = context.Courses.Count().ToString();
                    lblTotalQuizzes.Text = context.Quizzes.Count().ToString();
                    lblTotalEnrollments.Text = context.Enrollments.Count().ToString();
                }
            }
            catch (Exception)
            {
                // If there's an error loading statistics, show zeros
                lblTotalUsers.Text = "0";
                lblTotalCourses.Text = "0";
                lblTotalQuizzes.Text = "0";
                lblTotalEnrollments.Text = "0";
            }
        }
    }
}