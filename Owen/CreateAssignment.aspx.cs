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
    public partial class CreateAssignment : System.Web.UI.Page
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
                // Set minimum date to today - cannot select past dates, but can select future dates
                txtDueDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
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

        protected void btnCreateAssignment_Click(object sender, EventArgs e)
        {
            // Validate due date is not in the past
            DateTime dueDate = DateTime.Parse(txtDueDate.Text);
            if (dueDate < DateTime.Today)
            {
                lblMessage.Text = "Error: Due date cannot be set in the past.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string filePath = null;

            // Handle file upload if a file was selected
            if (fuAssignmentFile.HasFile)
            {
                try
                {
                    // Log file information for debugging
                    System.Diagnostics.Debug.WriteLine(string.Format("File upload started: {0}", fuAssignmentFile.FileName));
                    System.Diagnostics.Debug.WriteLine(string.Format("File size: {0} bytes", fuAssignmentFile.PostedFile.ContentLength));

                    // Validate file type (only PDF allowed)
                    string fileExtension = Path.GetExtension(fuAssignmentFile.FileName).ToLower();
                    if (fileExtension != ".pdf")
                    {
                        lblMessage.Text = "Error: Only PDF files are allowed.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    // Validate file size (max 10MB)
                    if (fuAssignmentFile.PostedFile.ContentLength > 10485760) // 10MB
                    {
                        lblMessage.Text = "Error: File size must be less than 10MB.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    // Create assignment files directory if it doesn't exist
                    string assignmentFilesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AssignmentFiles");
                    System.Diagnostics.Debug.WriteLine(string.Format("Assignment files path: {0}", assignmentFilesPath));

                    // Test if we can write to the directory
                    try
                    {
                        if (!Directory.Exists(assignmentFilesPath))
                        {
                            Directory.CreateDirectory(assignmentFilesPath);
                            System.Diagnostics.Debug.WriteLine("Created AssignmentFiles directory");
                        }

                        // Test write permissions by creating a test file
                        string testFilePath = Path.Combine(assignmentFilesPath, "test.txt");
                        File.WriteAllText(testFilePath, "test");
                        File.Delete(testFilePath);
                        System.Diagnostics.Debug.WriteLine("Directory write test successful");
                    }
                    catch (Exception dirEx)
                    {
                        System.Diagnostics.Debug.WriteLine(string.Format("Directory access error: {0}", dirEx.Message));
                        lblMessage.Text = string.Format("Error: Cannot access file storage directory. {0}", dirEx.Message);
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    // Generate unique filename
                    string fileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(fuAssignmentFile.FileName);
                    string fullPath = Path.Combine(assignmentFilesPath, fileName);
                    System.Diagnostics.Debug.WriteLine(string.Format("Full file path: {0}", fullPath));

                    // Save the file
                    fuAssignmentFile.SaveAs(fullPath);
                    filePath = "/AssignmentFiles/" + fileName; // Use web-accessible path
                    System.Diagnostics.Debug.WriteLine(string.Format("File saved successfully: {0}", filePath));
                }
                catch (UnauthorizedAccessException ex)
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("UnauthorizedAccessException: {0}", ex.Message));
                    lblMessage.Text = "Error: No permission to save file. Please contact administrator.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                catch (IOException ex)
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("IOException: {0}", ex.Message));
                    lblMessage.Text = "Error: File system error occurred.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("Unexpected error in file upload: {0}", ex.Message));
                    System.Diagnostics.Debug.WriteLine(string.Format("Stack trace: {0}", ex.StackTrace));
                    lblMessage.Text = string.Format("Error uploading file: {0}", ex.Message);
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }

            using (var context = new LMSDbContext())
            {
                var assignment = new Assignment
                {
                    CourseId = int.Parse(ddlCourses.SelectedValue),
                    Title = txtTitle.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    DueDate = DateTime.Parse(txtDueDate.Text),
                    FilePath = filePath // Will be null if no file was uploaded
                    // Removed CreatedBy assignment due to database schema incompatibility
                };

                context.Assignments.Add(assignment);
                context.SaveChanges();

                string successMessage = "Assignment created successfully!";
                if (filePath != null)
                {
                    successMessage += " File uploaded successfully.";
                }

                lblMessage.Text = successMessage;
                lblMessage.ForeColor = System.Drawing.Color.Green;
                ClearForm();
            }
        }

        private void ClearForm()
        {
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtDueDate.Text = "";
            // Note: FileUpload control doesn't need to be cleared as it automatically clears after postback
        }
    }
}