using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity;
using System.IO;
using Owen.Models;

namespace Owen
{
    public partial class ManageResources : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"] == null ||
                !Session["Role"].ToString().Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadResources();
                LoadStatistics();
            }
        }

        private void LoadResources()
        {
            try
            {
                int teacherId = (int)Session["UserId"];

                using (var context = new LMSDbContext())
                {
                    var resources = context.Resources
                        .Include("Course")
                        .Where(r => r.UploadedBy == teacherId)
                        .OrderByDescending(r => r.ResourceId)
                        .ToList();

                    gvResources.DataSource = resources;
                    gvResources.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading resources: " + ex.Message, "danger");
            }
        }

        private void LoadStatistics()
        {
            try
            {
                int teacherId = (int)Session["UserId"];

                using (var context = new LMSDbContext())
                {
                    var resources = context.Resources
                        .Where(r => r.UploadedBy == teacherId)
                        .ToList();

                    // Total resources
                    lblTotalResources.Text = resources.Count.ToString();

                    // Calculate total file size
                    long totalSize = 0;
                    foreach (var resource in resources)
                    {
                        string filePath = Server.MapPath(resource.FilePath);
                        if (File.Exists(filePath))
                        {
                            FileInfo fileInfo = new FileInfo(filePath);
                            totalSize += fileInfo.Length;
                        }
                    }
                    lblTotalSize.Text = string.Format("{0:F2} MB", totalSize / (1024.0 * 1024.0));

                    // Count by type
                    lblPDFCount.Text = resources.Count(r => r.ResourceType == "PDF").ToString();
                    lblOtherCount.Text = resources.Count(r => r.ResourceType != "PDF").ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading statistics: " + ex.Message, "danger");
            }
        }

        protected void gvResources_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvResources.EditIndex = e.NewEditIndex;
            LoadResources();

            // Load courses dropdown for the editing row
            GridViewRow row = gvResources.Rows[e.NewEditIndex];
            DropDownList ddlCourse = (DropDownList)row.FindControl("ddlCourse");

            if (ddlCourse != null)
            {
                int teacherId = (int)Session["UserId"];
                using (var context = new LMSDbContext())
                {
                    var courses = context.Courses.Where(c => c.TeacherId == teacherId).ToList();
                    ddlCourse.DataSource = courses;
                    ddlCourse.DataTextField = "Name";
                    ddlCourse.DataValueField = "CourseId";
                    ddlCourse.DataBind();

                    // Set current course as selected
                    int resourceId = (int)gvResources.DataKeys[e.NewEditIndex].Value;
                    var resource = context.Resources.FirstOrDefault(r => r.ResourceId == resourceId);
                    if (resource != null)
                    {
                        ddlCourse.SelectedValue = resource.CourseId.ToString();
                    }
                }
            }
        }

        protected void gvResources_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvResources.EditIndex = -1;
            LoadResources();
        }

        protected void gvResources_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int resourceId = (int)gvResources.DataKeys[e.RowIndex].Value;
                GridViewRow row = gvResources.Rows[e.RowIndex];

                TextBox txtTitle = (TextBox)row.FindControl("txtTitle");
                DropDownList ddlCourse = (DropDownList)row.FindControl("ddlCourse");

                if (txtTitle != null && ddlCourse != null)
                {
                    using (var context = new LMSDbContext())
                    {
                        var resource = context.Resources.FirstOrDefault(r => r.ResourceId == resourceId);
                        if (resource != null)
                        {
                            resource.Title = txtTitle.Text.Trim();
                            resource.CourseId = int.Parse(ddlCourse.SelectedValue);

                            context.SaveChanges();
                            ShowMessage("Resource updated successfully!", "success");
                        }
                    }
                }

                gvResources.EditIndex = -1;
                LoadResources();
                LoadStatistics();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating resource: " + ex.Message, "danger");
            }
        }

        protected void gvResources_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int resourceId = (int)gvResources.DataKeys[e.RowIndex].Value;

                using (var context = new LMSDbContext())
                {
                    var resource = context.Resources.FirstOrDefault(r => r.ResourceId == resourceId);
                    if (resource != null)
                    {
                        // Delete physical file
                        string filePath = Server.MapPath(resource.FilePath);
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }

                        // Delete database record
                        context.Resources.Remove(resource);
                        context.SaveChanges();

                        ShowMessage("Resource deleted successfully!", "success");
                    }
                }

                LoadResources();
                LoadStatistics();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting resource: " + ex.Message, "danger");
            }
        }

        protected void gvResources_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Handle any additional commands if needed
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = "alert alert-" + type;
            pnlMessage.Visible = true;
        }
    }
}