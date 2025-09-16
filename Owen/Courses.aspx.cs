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
    public partial class Courses : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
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
            try
            {
                int currentUserId = (int)Session["UserId"];
                string userRole = Session["Role"].ToString();

                using (var context = new LMSDbContext())
                {
                    var courses = context.Courses
                        .Include("Teacher")
                        .Include("Enrollments")
                        .Select(c => new
                        {
                            c.CourseId,
                            c.Name,
                            c.Description,
                            c.EnrollmentCode,
                            TeacherName = c.Teacher != null ? c.Teacher.Username : "Not Assigned",
                            StudentCount = c.Enrollments.Count(),
                            IsEnrolled = userRole == "Student" ? c.Enrollments.Any(e => e.StudentId == currentUserId) : false
                        })
                        .ToList();

                    if (courses.Count == 0)
                    {
                        pnlEmpty.Visible = true;
                        gvCourses.Visible = false;
                    }
                    else
                    {
                        pnlEmpty.Visible = false;
                        gvCourses.Visible = true;
                        gvCourses.DataSource = courses;
                        gvCourses.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                // Show error if database connection fails
                ShowMessage(string.Format("Database Error: {0}", ex.Message), "alert-danger");
                pnlEmpty.Visible = true;
                gvCourses.Visible = false;
            }
        }

        protected void gvCourses_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get the enroll button
                Button btnEnroll = (Button)e.Row.FindControl("btnEnroll");

                if (btnEnroll != null)
                {
                    // Check if student is already enrolled (using the IsEnrolled property from our anonymous object)
                    bool isEnrolled = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsEnrolled"));

                    if (isEnrolled)
                    {
                        // Disable the button and change its appearance
                        btnEnroll.Enabled = false;
                        btnEnroll.Text = "Already Enrolled";
                        btnEnroll.CssClass = "btn btn-secondary btn-sm";
                    }
                }
            }
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int courseId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Enroll")
            {
                // Check if user is a student
                if (Session["Role"].ToString() != "Student")
                {
                    ShowMessage("Only students can enroll in courses.", "alert-danger");
                    return;
                }

                // Check if student is already enrolled in this course
                int studentId = (int)Session["UserId"];
                using (var context = new LMSDbContext())
                {
                    var existingEnrollment = context.Enrollments
                        .FirstOrDefault(en => en.CourseId == courseId && en.StudentId == studentId);

                    if (existingEnrollment != null)
                    {
                        ShowMessage("You are already enrolled in this course.", "alert-warning");
                        return;
                    }
                }

                // Store course ID and show enrollment modal
                hfSelectedCourseId.Value = courseId.ToString();
                txtEnrollmentCode.Text = "";
                lblEnrollMessage.Text = "";

                // Update the enrollment modal UpdatePanel
                upEnrollModal.Update();

                // Trigger modal show using Bootstrap 5 API with improved error handling
                ScriptManager.RegisterStartupScript(this, this.GetType(), "showEnrollModal",
                    @"setTimeout(function() {
                        try {
                            // Hide any existing modals first
                            const existingModal = bootstrap.Modal.getInstance(document.getElementById('detailsModal'));
                            if (existingModal) {
                                existingModal.hide();
                            }
                            
                            // Clean up any leftover backdrops
                            const backdrops = document.querySelectorAll('.modal-backdrop');
                            backdrops.forEach(backdrop => backdrop.remove());
                            document.body.classList.remove('modal-open');
                            
                            // Show the enrollment modal
                            const modal = new bootstrap.Modal(document.getElementById('enrollModal'), {
                                backdrop: 'static',
                                keyboard: false
                            });
                            modal.show();
                            
                            // Focus on the enrollment code input
                            setTimeout(function() {
                                const input = document.getElementById('" + txtEnrollmentCode.ClientID + @"');
                                if (input) input.focus();
                            }, 300);
                        } catch (e) {
                            console.error('Error showing enrollment modal:', e);
                        }
                    }, 100);", true);
            }
            else if (e.CommandName == "ViewDetails")
            {
                // Debug: Show that the method is being called
                System.Diagnostics.Debug.WriteLine(string.Format("ViewDetails clicked for course ID: {0}", courseId));
                ShowMessage(string.Format("Loading details for course ID: {0}", courseId), "alert-info");

                // Clear previous data and show loading state
                lblDetailCourseName.Text = "Loading...";
                lblDetailTeacherName.Text = "Loading...";
                lblDetailDescription.Text = "Loading...";
                lblDetailStudentCount.Text = "Loading...";

                // Update the modal immediately to show loading state
                upDetailsModal.Update();

                // Now load the course details
                ShowCourseDetails(courseId);

                // Update again after loading data
                upDetailsModal.Update();

                // Use Bootstrap 5 modal API with a slight delay to ensure UpdatePanel is ready
                ScriptManager.RegisterStartupScript(this, this.GetType(), "showDetailsModal",
                    "setTimeout(function() { const modal = new bootstrap.Modal(document.getElementById('detailsModal')); modal.show(); }, 200);", true);
            }
        }

        private void ShowCourseDetails(int courseId)
        {
            // Debug: Log the courseId
            System.Diagnostics.Debug.WriteLine(string.Format("ShowCourseDetails called with courseId: {0}", courseId));

            try
            {
                using (var context = new LMSDbContext())
                {
                    // Debug: Check if context is working
                    System.Diagnostics.Debug.WriteLine("Database context created");

                    var course = context.Courses
                        .Include("Teacher")
                        .Include("Enrollments")
                        .FirstOrDefault(c => c.CourseId == courseId);

                    // Debug: Check if course was found
                    System.Diagnostics.Debug.WriteLine(string.Format("Course query result: {0}", (course != null ? "Found" : "Not found")));

                    if (course != null)
                    {
                        // Debug: Log course details
                        System.Diagnostics.Debug.WriteLine(string.Format("Course Name: {0}", course.Name));
                        System.Diagnostics.Debug.WriteLine(string.Format("Course Description: {0}", course.Description));
                        System.Diagnostics.Debug.WriteLine(string.Format("Teacher: {0}", (course.Teacher != null ? course.Teacher.Username : "Null")));
                        System.Diagnostics.Debug.WriteLine(string.Format("Enrollments Count: {0}", course.Enrollments.Count()));

                        lblDetailCourseName.Text = course.Name ?? "No Name";
                        lblDetailDescription.Text = course.Description ?? "No Description";
                        lblDetailTeacherName.Text = course.Teacher != null ? course.Teacher.Username : "Not Assigned";
                        lblDetailStudentCount.Text = course.Enrollments.Count().ToString();
                        hfSelectedCourseId.Value = courseId.ToString();

                        // Show "View Students" button only if current user is the teacher of this course
                        if (Session["Role"] != null && Session["Role"].ToString() == "Teacher" &&
                            Session["UserId"] != null && course.TeacherId == (int)Session["UserId"])
                        {
                            btnViewStudents.Visible = true;
                        }
                        else
                        {
                            btnViewStudents.Visible = false;
                        }

                        // Debug: Confirm labels were set
                        System.Diagnostics.Debug.WriteLine("Labels updated successfully");

                        // Debug: Add to message
                        ShowMessage(string.Format("Course found: {0}", course.Name), "alert-success");
                    }
                    else
                    {
                        // Course not found - show debug info
                        System.Diagnostics.Debug.WriteLine(string.Format("Course with ID {0} not found in database", courseId));

                        lblDetailCourseName.Text = string.Format("Course ID {0} not found", courseId);
                        lblDetailDescription.Text = "Course not found in database";
                        lblDetailTeacherName.Text = "N/A";
                        lblDetailStudentCount.Text = "0";
                        btnViewStudents.Visible = false;
                        ShowMessage(string.Format("Course ID {0} not found in database", courseId), "alert-warning");
                    }
                }
            }
            catch (Exception ex)
            {
                // Debug: Log the exception
                System.Diagnostics.Debug.WriteLine(string.Format("Exception in ShowCourseDetails: {0}", ex.Message));
                System.Diagnostics.Debug.WriteLine(string.Format("Stack Trace: {0}", ex.StackTrace));

                // Show error details
                lblDetailCourseName.Text = string.Format("Error: {0}", ex.Message);
                lblDetailDescription.Text = string.Format("Stack Trace: {0}", ex.StackTrace);
                lblDetailTeacherName.Text = "Error";
                lblDetailStudentCount.Text = "0";
                btnViewStudents.Visible = false;
                ShowMessage(string.Format("Database error: {0}", ex.Message), "alert-danger");
            }
        }

        protected void btnConfirmEnroll_Click(object sender, EventArgs e)
        {
            string code = txtEnrollmentCode.Text.Trim();
            int studentId = (int)Session["UserId"];

            // Validate and parse course ID
            int courseId;
            if (string.IsNullOrEmpty(hfSelectedCourseId.Value) || !int.TryParse(hfSelectedCourseId.Value, out courseId))
            {
                lblEnrollMessage.Text = "Invalid course selected. Please try again.";
                return;
            }

            using (var context = new LMSDbContext())
            {
                var course = context.Courses.FirstOrDefault(c => c.CourseId == courseId && c.EnrollmentCode == code);
                if (course != null)
                {
                    // Check if already enrolled
                    var existing = context.Enrollments.FirstOrDefault(en => en.CourseId == courseId && en.StudentId == studentId);
                    if (existing == null)
                    {
                        var enrollment = new Enrollment
                        {
                            CourseId = courseId,
                            StudentId = studentId,
                            DateEnrolled = DateTime.Now
                        };
                        context.Enrollments.Add(enrollment);
                        context.SaveChanges();

                        ShowMessage("Successfully enrolled in the course!", "alert-success");
                        LoadCourses();
                        upCourses.Update(); // Update the courses grid

                        // Hide modal using Bootstrap 5 API with improved cleanup
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "hideEnrollModal",
                            @"setTimeout(function() {
                                try {
                                    const modal = bootstrap.Modal.getInstance(document.getElementById('enrollModal'));
                                    if (modal) {
                                        modal.hide();
                                    }
                                    
                                    // Clean up backdrops and body classes
                                    setTimeout(function() {
                                        const backdrops = document.querySelectorAll('.modal-backdrop');
                                        backdrops.forEach(backdrop => backdrop.remove());
                                        document.body.classList.remove('modal-open');
                                        document.body.style.removeProperty('padding-right');
                                        document.body.style.removeProperty('overflow');
                                    }, 300);
                                } catch (e) {
                                    console.error('Error hiding enrollment modal:', e);
                                }
                            }, 100);", true);
                    }
                    else
                    {
                        lblEnrollMessage.Text = "You are already enrolled in this course.";
                    }
                }
                else
                {
                    lblEnrollMessage.Text = "Invalid enrollment code.";
                }
            }
        }

        protected void btnEnrollFromDetails_Click(object sender, EventArgs e)
        {
            // Check if user is a student
            if (Session["Role"].ToString() != "Student")
            {
                ShowMessage("Only students can enroll in courses.", "alert-danger");
                return;
            }

            // Validate and parse course ID
            int courseId;
            if (string.IsNullOrEmpty(hfSelectedCourseId.Value) || !int.TryParse(hfSelectedCourseId.Value, out courseId))
            {
                ShowMessage("Invalid course selected. Please try again.", "alert-danger");
                return;
            }

            txtEnrollmentCode.Text = "";
            lblEnrollMessage.Text = "";

            // Update the enrollment modal UpdatePanel
            upEnrollModal.Update();

            ScriptManager.RegisterStartupScript(this, this.GetType(), "HideddetailsModal", @"
                var modal = bootstrap.Modal.getInstance(document.getElementById('detailsModal'));
                if(modal) modal.hide();
                document.body.classList.remove('modal-open');
                var backdrops = document.getElementsByClassName('modal-backdrop');
                while(backdrops.length) { backdrops[0].parentNode.removeChild(backdrops[0]); }
            ", true);

            // Hide details modal and show enroll modal using Bootstrap 5 API with improved handling
            ScriptManager.RegisterStartupScript(this, this.GetType(), "switchModals",
                @"setTimeout(function() {
                    try {
                        // Hide the details modal
                        const detailsModal = bootstrap.Modal.getInstance(document.getElementById('detailsModal'));
                        if (detailsModal) {
                            detailsModal.hide();
                        }
                        
                        var modal = bootstrap.Modal.getInstance(document.getElementById('addQuestionModal'));
                        if(detailsModal) detailsModal.hide();
                        document.body.classList.remove('modal-open');
                        var backdrops = document.getElementsByClassName('modal-backdrop');
                        while(backdrops.length) { backdrops[0].parentNode.removeChild(backdrops[0]); }


                        // Clean up and show enrollment modal
                        setTimeout(function() {
                            // Clean up any leftover backdrops
                            const backdrops = document.querySelectorAll('.modal-backdrop');
                            backdrops.forEach(backdrop => backdrop.remove());
                            document.body.classList.remove('modal-open');
                            document.body.style.removeProperty('padding-right');
                            document.body.style.removeProperty('overflow');
                            
                            // Show the enrollment modal
                            const enrollModal = new bootstrap.Modal(document.getElementById('enrollModal'), {
                                backdrop: 'static',
                                keyboard: false
                            });
                            enrollModal.show();
                            
                            // Focus on the enrollment code input
                            setTimeout(function() {
                                const input = document.getElementById('" + txtEnrollmentCode.ClientID + @"');
                                if (input) input.focus();
                            }, 300);
                        }, 300);
                    } catch (e) {
                        console.error('Error switching modals:', e);
                    }
                }, 100);", true);
        }

        protected void btnViewStudents_Click(object sender, EventArgs e)
        {
            // Check if user is a teacher
            if (Session["Role"] == null || Session["Role"].ToString() != "Teacher")
            {
                ShowMessage("Only teachers can view course students.", "alert-danger");
                return;
            }

            // Validate and parse course ID
            int courseId;
            if (string.IsNullOrEmpty(hfSelectedCourseId.Value) || !int.TryParse(hfSelectedCourseId.Value, out courseId))
            {
                ShowMessage("Invalid course selected. Please try again.", "alert-danger");
                return;
            }

            // Verify that the current teacher owns this course
            using (var context = new LMSDbContext())
            {
                var course = context.Courses.FirstOrDefault(c => c.CourseId == courseId);
                if (course != null && course.TeacherId == (int)Session["UserId"])
                {
                    // Redirect to ViewCourseStudents page with course ID
                    Response.Redirect(string.Format("ViewCourseStudents.aspx?courseId={0}", courseId));
                }
                else
                {
                    ShowMessage("You can only view students for courses you teach.", "alert-danger");
                }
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