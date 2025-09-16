using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using Owen.Models;

namespace Owen
{
    public partial class SubmitAssignment : System.Web.UI.Page
    {
        // Declare the new controls
        protected Repeater rptTeacherFiles;
        protected HtmlGenericControl teacherFiles;
        protected HtmlGenericControl submissionStatus;
        protected Label lblSubmissionDate;
        protected Label lblSubmittedFile;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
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
            int studentId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var enrolledCourseIds = context.Enrollments
                    .Where(e => e.StudentId == studentId)
                    .Select(e => e.CourseId)
                    .ToList();

                var assignments = context.Assignments
                    .Where(a => enrolledCourseIds.Contains(a.CourseId))
                    .ToList();

                ddlAssignments.DataSource = assignments;
                ddlAssignments.DataTextField = "Title";
                ddlAssignments.DataValueField = "AssignmentId";
                ddlAssignments.DataBind();
                ddlAssignments.Items.Insert(0, new ListItem("-- Select Assignment --", "0"));
            }
        }

        protected void ddlAssignments_SelectedIndexChanged(object sender, EventArgs e)
        {
            int assignmentId = int.Parse(ddlAssignments.SelectedValue);
            if (assignmentId > 0)
            {
                LoadAssignmentDetails(assignmentId);
                lblMessage.Text = ""; // Clear any previous messages
            }
            else
            {
                assignmentDetails.Visible = false;
                lblMessage.Text = ""; // Clear any previous messages
            }
        }

        private void LoadAssignmentDetails(int assignmentId)
        {
            using (var context = new LMSDbContext())
            {
                var assignment = context.Assignments.Find(assignmentId);
                if (assignment != null)
                {
                    lblTitle.Text = assignment.Title;
                    lblDescription.Text = assignment.Description;
                    lblDueDate.Text = assignment.DueDate.ToString("yyyy-MM-dd");
                    assignmentDetails.Visible = true;

                    // Load teacher-uploaded files
                    LoadTeacherFiles(assignment);

                    // Check if student has already submitted
                    CheckSubmissionStatus(assignmentId);
                }
            }
        }

        private void CheckSubmissionStatus(int assignmentId)
        {
            int studentId = (int)Session["UserId"];

            using (var context = new LMSDbContext())
            {
                var existingSubmission = context.AssignmentSubmissions
                    .FirstOrDefault(s => s.AssignmentId == assignmentId && s.StudentId == studentId);

                if (existingSubmission != null)
                {
                    // Student has already submitted - hide submission controls and show status
                    fuFile.Visible = false;
                    btnSubmit.Visible = false;

                    // Show submission status
                    submissionStatus.Visible = true;
                    lblSubmissionDate.Text = existingSubmission.DateSubmitted.ToString("MMMM dd, yyyy 'at' hh:mm tt");

                    if (!string.IsNullOrEmpty(existingSubmission.FilePath))
                    {
                        lblSubmittedFile.Text = Path.GetFileName(existingSubmission.FilePath);
                    }
                    else
                    {
                        lblSubmittedFile.Text = "No file attached";
                    }
                }
                else
                {
                    // Student hasn't submitted yet - show submission controls
                    fuFile.Visible = true;
                    btnSubmit.Visible = true;
                    submissionStatus.Visible = false;
                }
            }
        }

        private void LoadTeacherFiles(Assignment assignment)
        {
            if (!string.IsNullOrEmpty(assignment.FilePath))
            {
                var fileList = new List<TeacherFileInfo>();

                // Handle single file
                string fullPath = Server.MapPath(assignment.FilePath);
                if (System.IO.File.Exists(fullPath))
                {
                    var fileInfo = new System.IO.FileInfo(fullPath);
                    fileList.Add(new TeacherFileInfo
                    {
                        FileName = Path.GetFileName(assignment.FilePath),
                        FilePath = assignment.FilePath,
                        FileSize = FormatFileSize(fileInfo.Length)
                    });
                }

                if (fileList.Count > 0)
                {
                    rptTeacherFiles.DataSource = fileList;
                    rptTeacherFiles.DataBind();
                    teacherFiles.Visible = true;
                }
                else
                {
                    teacherFiles.Visible = false;
                }
            }
            else
            {
                teacherFiles.Visible = false;
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double size = bytes;

            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size /= 1024;
            }

            return string.Format("{0:0.##} {1}", size, sizes[order]);
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            LinkButton lnkDownload = (LinkButton)sender;
            string filePath = lnkDownload.CommandArgument;

            if (!string.IsNullOrEmpty(filePath))
            {
                string fullPath = Server.MapPath(filePath);
                if (System.IO.File.Exists(fullPath))
                {
                    string fileName = Path.GetFileName(fullPath);
                    Response.Clear();
                    Response.ContentType = GetContentType(fileName);
                    Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}", fileName));
                    Response.TransmitFile(fullPath);
                    Response.End();
                }
                else
                {
                    lblMessage.Text = "File not found.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        private string GetContentType(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLower();
            switch (extension)
            {
                case ".pdf": return "application/pdf";
                case ".doc": return "application/msword";
                case ".docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xls": return "application/vnd.ms-excel";
                case ".xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".ppt": return "application/vnd.ms-powerpoint";
                case ".pptx": return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                case ".txt": return "text/plain";
                case ".jpg": case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".gif": return "image/gif";
                default: return "application/octet-stream";
            }
        }

        public class TeacherFileInfo
        {
            public string FileName { get; set; }
            public string FilePath { get; set; }
            public string FileSize { get; set; }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!fuFile.HasFile)
            {
                lblMessage.Text = "Please select a file to submit.";
                lblMessage.CssClass = "alert alert-warning";
                return;
            }

            int assignmentId = int.Parse(ddlAssignments.SelectedValue);
            int studentId = (int)Session["UserId"];

            using (var context = new LMSDbContext())
            {
                // Double-check if already submitted (extra security)
                var existing = context.AssignmentSubmissions
                    .FirstOrDefault(s => s.AssignmentId == assignmentId && s.StudentId == studentId);

                if (existing != null)
                {
                    lblMessage.Text = "You have already submitted this assignment. Multiple submissions are not allowed.";
                    lblMessage.CssClass = "alert alert-danger";

                    // Refresh the submission status display
                    CheckSubmissionStatus(assignmentId);
                    return;
                }

                // Process the file upload
                string fileName = Path.GetFileName(fuFile.FileName);
                string filePath = Server.MapPath("~/Submissions/") + fileName;
                string directory = Server.MapPath("~/Submissions/");

                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                try
                {
                    fuFile.SaveAs(filePath);

                    var submission = new AssignmentSubmission
                    {
                        AssignmentId = assignmentId,
                        StudentId = studentId,
                        FilePath = "~/Submissions/" + fileName,
                        DateSubmitted = DateTime.Now
                    };

                    context.AssignmentSubmissions.Add(submission);
                    context.SaveChanges();

                    lblMessage.Text = "Assignment submitted successfully!";
                    lblMessage.CssClass = "alert alert-success";

                    // Hide submission controls and show status
                    CheckSubmissionStatus(assignmentId);
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error submitting assignment: " + ex.Message;
                    lblMessage.CssClass = "alert alert-danger";
                }
            }
        }
    }
}