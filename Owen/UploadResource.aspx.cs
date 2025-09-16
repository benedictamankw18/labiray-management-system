using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Owen.Models;

namespace Owen
{
    public partial class UploadResource : System.Web.UI.Page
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
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (fuFile.HasFile)
            {
                string fileName = Path.GetFileName(fuFile.FileName);
                string filePath = Server.MapPath("~/Uploads/") + fileName;
                string directory = Server.MapPath("~/Uploads/");

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                fuFile.SaveAs(filePath);

                string resourceType = GetResourceType(fileName);

                using (var context = new LMSDbContext())
                {
                    var resource = new Resource
                    {
                        CourseId = int.Parse(ddlCourses.SelectedValue),
                        Title = txtTitle.Text.Trim(),
                        FilePath = "~/Uploads/" + fileName,
                        ResourceType = resourceType,
                        UploadedBy = (int)Session["UserId"]
                    };
                    context.Resources.Add(resource);
                    context.SaveChanges();
                }

                lblMessage.Text = "Resource uploaded successfully!";
            }
            else
            {
                lblMessage.Text = "Please select a file.";
            }
        }

        private string GetResourceType(string fileName)
        {
            string ext = Path.GetExtension(fileName).ToLower();
            if (ext == ".pdf") return "PDF";
            if (ext == ".doc" || ext == ".docx") return "DOC";
            if (ext == ".jpg" || ext == ".png" || ext == ".gif") return "Image";
            if (ext == ".mp4" || ext == ".avi") return "Video";
            return "Other";
        }
    }
}