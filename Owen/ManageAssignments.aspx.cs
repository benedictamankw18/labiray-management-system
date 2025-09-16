using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class ManageAssignments : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Teacher")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadAssignments();
            }
        }

        private void LoadAssignments()
        {
            int teacherId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var assignments = context.Assignments
                    .Include("Course")
                    .Where(a => a.Course.TeacherId == teacherId)
                    .OrderByDescending(a => a.DueDate)
                    .ToList();

                if (assignments.Count == 0)
                {
                    pnlEmpty.Visible = true;
                    gvAssignments.Visible = false;
                }
                else
                {
                    pnlEmpty.Visible = false;
                    gvAssignments.Visible = true;
                    gvAssignments.DataSource = assignments;
                    gvAssignments.DataBind();
                }
            }
        }

        protected void gvAssignments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // This method is required for the GridView but we handle everything in the specific event handlers
        }

        protected void gvAssignments_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvAssignments.EditIndex = e.NewEditIndex;
            LoadAssignments();

            // Populate the course dropdown in edit mode
            GridViewRow row = gvAssignments.Rows[e.NewEditIndex];
            DropDownList ddlCourses = (DropDownList)row.FindControl("ddlCourses");

            int teacherId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var courses = context.Courses.Where(c => c.TeacherId == teacherId).ToList();
                ddlCourses.DataSource = courses;
                ddlCourses.DataTextField = "Name";
                ddlCourses.DataValueField = "CourseId";
                ddlCourses.DataBind();

                // Set the selected value to the current course
                int assignmentId = (int)gvAssignments.DataKeys[e.NewEditIndex].Value;
                var assignment = context.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);
                if (assignment != null)
                {
                    ddlCourses.SelectedValue = assignment.CourseId.ToString();
                }
            }
        }

        protected void gvAssignments_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvAssignments.EditIndex = -1;
            LoadAssignments();
        }

        protected void gvAssignments_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                GridViewRow row = gvAssignments.Rows[e.RowIndex];
                int assignmentId = (int)gvAssignments.DataKeys[e.RowIndex].Value;

                TextBox txtTitle = (TextBox)row.FindControl("txtTitle");
                TextBox txtDescription = (TextBox)row.FindControl("txtDescription");
                DropDownList ddlCourses = (DropDownList)row.FindControl("ddlCourses");
                TextBox txtDueDate = (TextBox)row.FindControl("txtDueDate");

                // Validate due date
                DateTime dueDate = DateTime.Parse(txtDueDate.Text);
                if (dueDate < DateTime.Today)
                {
                    ShowMessage("Error: Due date cannot be set in the past.", "alert-danger");
                    return;
                }

                using (var context = new LMSDbContext())
                {
                    var assignment = context.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);
                    if (assignment != null)
                    {
                        assignment.Title = txtTitle.Text.Trim();
                        assignment.Description = txtDescription.Text.Trim();
                        assignment.CourseId = int.Parse(ddlCourses.SelectedValue);
                        assignment.DueDate = dueDate;

                        context.SaveChanges();
                        ShowMessage("Assignment updated successfully!", "alert-success");
                    }
                }

                gvAssignments.EditIndex = -1;
                LoadAssignments();
            }
            catch (Exception ex)
            {
                ShowMessage(string.Format("Error updating assignment: {0}", ex.Message), "alert-danger");
            }
        }

        protected void gvAssignments_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int assignmentId = (int)gvAssignments.DataKeys[e.RowIndex].Value;

                using (var context = new LMSDbContext())
                {
                    var assignment = context.Assignments.FirstOrDefault(a => a.AssignmentId == assignmentId);
                    if (assignment != null)
                    {
                        // Delete associated file if it exists
                        if (!string.IsNullOrEmpty(assignment.FilePath))
                        {
                            try
                            {
                                string filePath = Server.MapPath(assignment.FilePath);
                                if (System.IO.File.Exists(filePath))
                                {
                                    System.IO.File.Delete(filePath);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Log the error but continue with assignment deletion
                                System.Diagnostics.Debug.WriteLine(string.Format("Error deleting file: {0}", ex.Message));
                            }
                        }

                        context.Assignments.Remove(assignment);
                        context.SaveChanges();
                        ShowMessage("Assignment deleted successfully!", "alert-success");
                    }
                }

                LoadAssignments();
            }
            catch (Exception ex)
            {
                ShowMessage(string.Format("Error deleting assignment: {0}", ex.Message), "alert-danger");
            }
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = "alert " + cssClass;
            pnlMessage.Visible = true;
        }
    }
}