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
    public partial class ViewResources : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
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
            int studentId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var courses = context.Enrollments
                    .Where(e => e.StudentId == studentId)
                    .Include("Course")
                    .Select(e => e.Course)
                    .ToList();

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
                LoadResources(courseId);
            }
        }

        private void LoadResources(int courseId)
        {
            using (var context = new LMSDbContext())
            {
                var resources = context.Resources.Where(r => r.CourseId == courseId).ToList();
                gvResources.DataSource = resources;
                gvResources.DataBind();
            }
        }
    }
}