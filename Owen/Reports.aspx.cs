using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.Entity;
using Owen.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace Owen
{
    public partial class Reports : System.Web.UI.Page
    {
        private string currentReportType = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            // Restore currentReportType from ViewState if available
            if (ViewState["CurrentReportType"] != null)
            {
                currentReportType = ViewState["CurrentReportType"].ToString();
            }

            if (!IsPostBack)
            {
                LoadSummaryStatistics();
            }
        }

        private void LoadSummaryStatistics()
        {
            try
            {
                using (var context = new LMSDbContext())
                {
                    lblTotalUsers.Text = context.Users.Count().ToString();
                    lblTotalCourses.Text = context.Courses.Count().ToString();
                    lblTotalEnrollments.Text = context.Enrollments.Count().ToString();
                    lblActiveCourses.Text = context.Courses.Count(c => context.Enrollments.Any(e => e.CourseId == c.CourseId)).ToString();
                }
                divSummary.Visible = true;
            }
            catch (Exception)
            {
                // Handle database connection issues gracefully
                lblTotalUsers.Text = "N/A";
                lblTotalCourses.Text = "N/A";
                lblTotalEnrollments.Text = "N/A";
                lblActiveCourses.Text = "N/A";
            }
        }

        protected void btnGenerateUserReport_Click(object sender, EventArgs e)
        {
            currentReportType = "User";
            ViewState["CurrentReportType"] = currentReportType;
            reportTitle.InnerText = "User Report";

            gvReport.Columns.Clear();
            gvReport.AutoGenerateColumns = false;

            // Add columns
            gvReport.Columns.Add(new BoundField { DataField = "Username", HeaderText = "Username" });
            gvReport.Columns.Add(new BoundField { DataField = "Email", HeaderText = "Email" });
            gvReport.Columns.Add(new BoundField { DataField = "RoleName", HeaderText = "Role" });

            using (var context = new LMSDbContext())
            {
                var users = context.Users.Include("Role")
                    .Select(u => new
                    {
                        u.Username,
                        u.Email,
                        RoleName = u.Role.RoleName
                    })
                    .ToList();

                gvReport.DataSource = users;
                gvReport.DataBind();
            }

            gvReport.Visible = true;
            btnExportPDF.Visible = true;
        }

        protected void btnGenerateCourseReport_Click(object sender, EventArgs e)
        {
            currentReportType = "Course";
            ViewState["CurrentReportType"] = currentReportType;
            reportTitle.InnerText = "Course Report";

            gvReport.Columns.Clear();
            gvReport.AutoGenerateColumns = false;

            // Add columns
            gvReport.Columns.Add(new BoundField { DataField = "CourseName", HeaderText = "Course Name" });
            gvReport.Columns.Add(new BoundField { DataField = "Description", HeaderText = "Description" });
            gvReport.Columns.Add(new BoundField { DataField = "TeacherName", HeaderText = "Teacher" });
            gvReport.Columns.Add(new BoundField { DataField = "EnrollmentCode", HeaderText = "Enrollment Code" });
            gvReport.Columns.Add(new BoundField { DataField = "StudentCount", HeaderText = "Enrolled Students" });
            gvReport.Columns.Add(new BoundField { DataField = "QuizCount", HeaderText = "Quizzes" });
            gvReport.Columns.Add(new BoundField { DataField = "AssignmentCount", HeaderText = "Assignments" });
            gvReport.Columns.Add(new BoundField { DataField = "ResourceCount", HeaderText = "Resources" });

            using (var context = new LMSDbContext())
            {
                var courses = context.Courses
                    .Include("Teacher")
                    .Include("Enrollments")
                    .Select(c => new
                    {
                        CourseName = c.Name,
                        c.Description,
                        TeacherName = c.Teacher != null ? c.Teacher.Username : "Not Assigned",
                        c.EnrollmentCode,
                        StudentCount = c.Enrollments.Count,
                        QuizCount = context.Quizzes.Count(q => q.CourseId == c.CourseId),
                        AssignmentCount = context.Assignments.Count(a => a.CourseId == c.CourseId),
                        ResourceCount = context.Resources.Count(r => r.CourseId == c.CourseId)
                    })
                    .ToList();

                gvReport.DataSource = courses;
                gvReport.DataBind();
            }

            gvReport.Visible = true;
            btnExportPDF.Visible = true;
        }

        protected void btnGenerateEnrollmentReport_Click(object sender, EventArgs e)
        {
            currentReportType = "Enrollment";
            ViewState["CurrentReportType"] = currentReportType;
            reportTitle.InnerText = "Enrollment Report";

            gvReport.Columns.Clear();
            gvReport.AutoGenerateColumns = false;

            // Add columns
            gvReport.Columns.Add(new BoundField { DataField = "StudentName", HeaderText = "Student Name" });
            gvReport.Columns.Add(new BoundField { DataField = "StudentEmail", HeaderText = "Student Email" });
            gvReport.Columns.Add(new BoundField { DataField = "CourseName", HeaderText = "Course Name" });
            gvReport.Columns.Add(new BoundField { DataField = "TeacherName", HeaderText = "Teacher" });
            gvReport.Columns.Add(new BoundField { DataField = "DateEnrolled", HeaderText = "Enrollment Date", DataFormatString = "{0:MM/dd/yyyy}" });
            gvReport.Columns.Add(new BoundField { DataField = "Status", HeaderText = "Status" });

            using (var context = new LMSDbContext())
            {
                var enrollments = context.Enrollments
                    .Include("Student")
                    .Include("Course")
                    .Include("Course.Teacher")
                    .Where(enrollment => enrollment.Student.RoleId == 3) // Only students
                    .Select(enrollment => new
                    {
                        StudentName = enrollment.Student.Username,
                        StudentEmail = enrollment.Student.Email,
                        CourseName = enrollment.Course.Name,
                        TeacherName = enrollment.Course.Teacher != null ? enrollment.Course.Teacher.Username : "Not Assigned",
                        enrollment.DateEnrolled,
                        Status = "Active"
                    })
                    .OrderBy(enrollment => enrollment.StudentName)
                    .ThenBy(enrollment => enrollment.CourseName)
                    .ToList();

                gvReport.DataSource = enrollments;
                gvReport.DataBind();
            }

            gvReport.Visible = true;
            btnExportPDF.Visible = true;
        }

        protected void btnGenerateActivityReport_Click(object sender, EventArgs e)
        {
            currentReportType = "Activity";
            ViewState["CurrentReportType"] = currentReportType;
            reportTitle.InnerText = "Activity Report";

            gvReport.Columns.Clear();
            gvReport.AutoGenerateColumns = false;

            // Add columns
            gvReport.Columns.Add(new BoundField { DataField = "CourseName", HeaderText = "Course Name" });
            gvReport.Columns.Add(new BoundField { DataField = "TeacherName", HeaderText = "Teacher" });
            gvReport.Columns.Add(new BoundField { DataField = "StudentCount", HeaderText = "Enrolled Students" });
            gvReport.Columns.Add(new BoundField { DataField = "QuizAttempts", HeaderText = "Quiz Attempts" });
            gvReport.Columns.Add(new BoundField { DataField = "SubmittedAssignments", HeaderText = "Submitted Assignments" });
            gvReport.Columns.Add(new BoundField { DataField = "TotalResources", HeaderText = "Total Resources" });
            gvReport.Columns.Add(new BoundField { DataField = "AverageGrade", HeaderText = "Avg Grade (%)" });

            using (var context = new LMSDbContext())
            {
                var activityData = context.Courses
                    .Include("Teacher")
                    .Include("Enrollments")
                    .Select(c => new
                    {
                        CourseName = c.Name,
                        TeacherName = c.Teacher != null ? c.Teacher.Username : "Not Assigned",
                        StudentCount = c.Enrollments.Count,
                        QuizAttempts = context.QuizAttempts.Count(qa => qa.Quiz.CourseId == c.CourseId),
                        SubmittedAssignments = context.AssignmentSubmissions.Count(asub => asub.Assignment.CourseId == c.CourseId),
                        TotalResources = context.Resources.Count(r => r.CourseId == c.CourseId),
                        AverageGrade = context.QuizAttempts
                            .Where(qa => qa.Quiz.CourseId == c.CourseId)
                            .Average(qa => (double?)qa.Score) ?? 0
                    })
                    .ToList();

                gvReport.DataSource = activityData;
                gvReport.DataBind();
            }

            gvReport.Visible = true;
            btnExportPDF.Visible = true;
        }

        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentReportType))
            {
                ShowMessage("Please generate a report first before exporting to PDF.", "alert-warning");
                return;
            }

            try
            {
                using (var context = new LMSDbContext())
                {
                    // Test database connection
                    context.Database.Connection.Open();
                    context.Database.Connection.Close();

                    Document document = new Document(PageSize.A4, 25, 25, 30, 30);
                    MemoryStream memoryStream = new MemoryStream();
                    PdfWriter writer = PdfWriter.GetInstance(document, memoryStream);
                    document.Open();

                    // Add title
                    Paragraph title = new Paragraph(reportTitle.InnerText, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18));
                    title.Alignment = Element.ALIGN_CENTER;
                    title.SpacingAfter = 20f;
                    document.Add(title);

                    // Add generation date
                    Paragraph date = new Paragraph("Generated on: " + DateTime.Now.ToString("MMMM dd, yyyy"), FontFactory.GetFont(FontFactory.HELVETICA, 10));
                    date.Alignment = Element.ALIGN_CENTER;
                    date.SpacingAfter = 20f;
                    document.Add(date);

                    // Add report table based on current report type
                    PdfPTable table = null;
                    switch (currentReportType)
                    {
                        case "User":
                            table = CreateUserReportTable(context);
                            break;
                        case "Course":
                            table = CreateCourseReportTable(context);
                            break;
                        case "Enrollment":
                            table = CreateEnrollmentReportTable(context);
                            break;
                        case "Activity":
                            table = CreateActivityReportTable(context);
                            break;
                        default:
                            if (string.IsNullOrEmpty(currentReportType))
                            {
                                ShowMessage("Please generate a report first before exporting to PDF.", "alert-warning");
                            }
                            else
                            {
                                ShowMessage("Invalid report type selected: " + currentReportType, "alert-danger");
                            }
                            return;
                    }

                    if (table != null)
                    {
                        document.Add(table);
                    }

                    document.Close();

                    // Send PDF to browser
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=" + currentReportType + "Report.pdf");
                    Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    Response.BinaryWrite(memoryStream.ToArray());
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                // Log the detailed error for debugging
                string errorMessage = "Error generating PDF: " + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += " Inner exception: " + ex.InnerException.Message;
                }
                ShowMessage(errorMessage, "alert-danger");
            }
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = "alert " + cssClass;
            pnlMessage.Visible = true;
        }

        private PdfPTable CreateUserReportTable(LMSDbContext context)
        {
            PdfPTable table = new PdfPTable(3);
            table.WidthPercentage = 100;

            // Add headers
            table.AddCell("Username");
            table.AddCell("Email");
            table.AddCell("Role");

            // Add data
            var users = context.Users.Include("Role").ToList();
            foreach (var user in users)
            {
                table.AddCell(user.Username);
                table.AddCell(user.Email);
                table.AddCell(user.Role.RoleName);
            }

            return table;
        }

        private PdfPTable CreateCourseReportTable(LMSDbContext context)
        {
            PdfPTable table = new PdfPTable(8);
            table.WidthPercentage = 100;

            // Add headers
            table.AddCell("Course Name");
            table.AddCell("Description");
            table.AddCell("Teacher");
            table.AddCell("Enrollment Code");
            table.AddCell("Students");
            table.AddCell("Quizzes");
            table.AddCell("Assignments");
            table.AddCell("Resources");

            // Add data
            var courses = context.Courses
                .Include("Teacher")
                .Include("Enrollments")
                .ToList();

            foreach (var course in courses)
            {
                try
                {
                    // Count quizzes and assignments without loading full collections
                    var quizCount = context.Quizzes.Count(q => q.CourseId == course.CourseId);
                    var assignmentCount = context.Assignments.Count(a => a.CourseId == course.CourseId);
                    var resourceCount = context.Resources.Count(r => r.CourseId == course.CourseId);

                    table.AddCell(course.Name);
                    table.AddCell(course.Description ?? "");
                    table.AddCell(course.Teacher != null ? course.Teacher.Username : "Not Assigned");
                    table.AddCell(course.EnrollmentCode ?? "");
                    table.AddCell(course.Enrollments.Count.ToString());
                    table.AddCell(quizCount.ToString());
                    table.AddCell(assignmentCount.ToString());
                    table.AddCell(resourceCount.ToString());
                }
                catch (Exception)
                {
                    // Handle individual course errors gracefully
                    table.AddCell(course.Name);
                    table.AddCell(course.Description ?? "");
                    table.AddCell(course.Teacher != null ? course.Teacher.Username : "Not Assigned");
                    table.AddCell(course.EnrollmentCode ?? "");
                    table.AddCell(course.Enrollments.Count.ToString());
                    table.AddCell("N/A");
                    table.AddCell("N/A");
                    table.AddCell("N/A");
                }
            }

            return table;
        }

        private PdfPTable CreateEnrollmentReportTable(LMSDbContext context)
        {
            PdfPTable table = new PdfPTable(6);
            table.WidthPercentage = 100;

            // Add headers
            table.AddCell("Student Name");
            table.AddCell("Student Email");
            table.AddCell("Course Name");
            table.AddCell("Teacher");
            table.AddCell("Enrollment Date");
            table.AddCell("Status");

            // Add data
            var enrollments = context.Enrollments
                .Include("Student")
                .Include("Student.Role")
                .Include("Course")
                .Include("Course.Teacher")
                .Where(enrollment => enrollment.Student.RoleId == 3)
                .OrderBy(enrollment => enrollment.Student.Username)
                .ThenBy(enrollment => enrollment.Course.Name)
                .ToList();

            foreach (var enrollment in enrollments)
            {
                table.AddCell(enrollment.Student.Username);
                table.AddCell(enrollment.Student.Email);
                table.AddCell(enrollment.Course.Name);
                table.AddCell(enrollment.Course.Teacher != null ? enrollment.Course.Teacher.Username : "Not Assigned");
                table.AddCell(enrollment.DateEnrolled.ToString("MM/dd/yyyy"));
                table.AddCell("Active");
            }

            return table;
        }

        private PdfPTable CreateActivityReportTable(LMSDbContext context)
        {
            PdfPTable table = new PdfPTable(7);
            table.WidthPercentage = 100;

            // Add headers
            table.AddCell("Course Name");
            table.AddCell("Teacher");
            table.AddCell("Enrolled Students");
            table.AddCell("Quiz Attempts");
            table.AddCell("Submitted Assignments");
            table.AddCell("Total Resources");
            table.AddCell("Average Grade (%)");

            // Add data
            var courses = context.Courses
                .Include("Teacher")
                .Include("Enrollments")
                .ToList();

            foreach (var course in courses)
            {
                try
                {
                    var quizAttempts = context.QuizAttempts.Count(qa => qa.Quiz.CourseId == course.CourseId);
                    var submittedAssignments = context.AssignmentSubmissions.Count(asub => asub.Assignment.CourseId == course.CourseId);
                    var resourceCount = context.Resources.Count(r => r.CourseId == course.CourseId);
                    var avgGrade = context.QuizAttempts
                        .Where(qa => qa.Quiz.CourseId == course.CourseId)
                        .Average(qa => (double?)qa.Score) ?? 0;

                    table.AddCell(course.Name);
                    table.AddCell(course.Teacher != null ? course.Teacher.Username : "Not Assigned");
                    table.AddCell(course.Enrollments.Count.ToString());
                    table.AddCell(quizAttempts.ToString());
                    table.AddCell(submittedAssignments.ToString());
                    table.AddCell(resourceCount.ToString());
                    table.AddCell(avgGrade.ToString("F1"));
                }
                catch (Exception)
                {
                    // Handle individual course errors gracefully
                    table.AddCell(course.Name);
                    table.AddCell(course.Teacher != null ? course.Teacher.Username : "Not Assigned");
                    table.AddCell(course.Enrollments.Count.ToString());
                    table.AddCell("0");
                    table.AddCell("0");
                    table.AddCell("0");
                    table.AddCell("N/A");
                }
            }

            return table;
        }
    }
}