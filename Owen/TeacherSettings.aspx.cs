using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class TeacherSettings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTeacherSettings();
            }
        }

        private void LoadTeacherSettings()
        {
            try
            {
                // Check if user is logged in and is a teacher
                if (Session["UserId"] == null || Session["Role"] == null ||
                    !Session["Role"].ToString().Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("~/Login.aspx");
                    return;
                }

                int teacherId = Convert.ToInt32(Session["UserId"]);

                using (var context = new LMSDbContext())
                {
                    var teacher = context.Users.FirstOrDefault(u => u.UserId == teacherId);
                    if (teacher != null)
                    {
                        // Load profile information - using existing fields
                        txtFirstName.Text = Session["FirstName"] != null ? Session["FirstName"].ToString() : "";
                        txtLastName.Text = Session["LastName"] != null ? Session["LastName"].ToString() : "";
                        txtEmail.Text = teacher.Email ?? "";
                        txtPhone.Text = Session["Phone"] != null ? Session["Phone"].ToString() : "";
                        txtDepartment.Text = Session["Department"] != null ? Session["Department"].ToString() : "";
                        txtOffice.Text = Session["Office"] != null ? Session["Office"].ToString() : "";
                        txtOfficeHours.Text = Session["OfficeHours"] != null ? Session["OfficeHours"].ToString() : "";
                        txtBio.Text = Session["Bio"] != null ? Session["Bio"].ToString() : "";
                    }

                    // Load teacher preferences (stored in session for now)
                    ddlDefaultView.SelectedValue = Session["DefaultView"] != null ? Session["DefaultView"].ToString() : "courses";
                    ddlItemsPerPage.SelectedValue = Session["ItemsPerPage"] != null ? Session["ItemsPerPage"].ToString() : "25";
                    ddlDateFormat.SelectedValue = Session["DateFormat"] != null ? Session["DateFormat"].ToString() : "MM/dd/yyyy";
                    ddlTimeFormat.SelectedValue = Session["TimeFormat"] != null ? Session["TimeFormat"].ToString() : "12";
                    chkShowCompleted.Checked = Session["ShowCompleted"] != null ? Convert.ToBoolean(Session["ShowCompleted"]) : true;
                    chkAutoSave.Checked = Session["AutoSave"] != null ? Convert.ToBoolean(Session["AutoSave"]) : true;

                    // Load notification settings
                    chkEmailNewSubmissions.Checked = Session["EmailNewSubmissions"] != null ? Convert.ToBoolean(Session["EmailNewSubmissions"]) : true;
                    chkEmailLateSubmissions.Checked = Session["EmailLateSubmissions"] != null ? Convert.ToBoolean(Session["EmailLateSubmissions"]) : true;
                    chkEmailGradeRequests.Checked = Session["EmailGradeRequests"] != null ? Convert.ToBoolean(Session["EmailGradeRequests"]) : true;
                    chkEmailCourseUpdates.Checked = Session["EmailCourseUpdates"] != null ? Convert.ToBoolean(Session["EmailCourseUpdates"]) : false;
                    chkNotifyDueDates.Checked = Session["NotifyDueDates"] != null ? Convert.ToBoolean(Session["NotifyDueDates"]) : true;
                    chkNotifySystemUpdates.Checked = Session["NotifySystemUpdates"] != null ? Convert.ToBoolean(Session["NotifySystemUpdates"]) : false;
                    ddlEmailFrequency.SelectedValue = Session["EmailFrequency"] != null ? Session["EmailFrequency"].ToString() : "immediate";

                    // Load grading preferences
                    ddlDefaultGradingScale.SelectedValue = Session["DefaultGradingScale"] != null ? Session["DefaultGradingScale"].ToString() : "percentage";
                    txtLatePenalty.Text = Session["LatePenalty"] != null ? Session["LatePenalty"].ToString() : "10";
                    chkAllowResubmissions.Checked = Session["AllowResubmissions"] != null ? Convert.ToBoolean(Session["AllowResubmissions"]) : true;
                    txtMaxResubmissions.Text = Session["MaxResubmissions"] != null ? Session["MaxResubmissions"].ToString() : "3";
                    chkShowRubrics.Checked = Session["ShowRubrics"] != null ? Convert.ToBoolean(Session["ShowRubrics"]) : true;
                    chkAnonymousGrading.Checked = Session["AnonymousGrading"] != null ? Convert.ToBoolean(Session["AnonymousGrading"]) : false;
                    txtFeedbackTemplate.Text = Session["FeedbackTemplate"] != null ? Session["FeedbackTemplate"].ToString() :
                        "Thank you for your submission. Your work demonstrates [strengths]. For improvement, please consider [areas for growth]. Overall grade: [grade]";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading settings: " + ex.Message, "danger");
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                int teacherId = Convert.ToInt32(Session["UserId"]);

                using (var context = new LMSDbContext())
                {
                    var teacher = context.Users.FirstOrDefault(u => u.UserId == teacherId);
                    if (teacher != null)
                    {
                        // Update email in database
                        teacher.Email = txtEmail.Text.Trim();
                        context.SaveChanges();

                        // Store additional profile information in session
                        Session["FirstName"] = txtFirstName.Text.Trim();
                        Session["LastName"] = txtLastName.Text.Trim();
                        Session["Phone"] = txtPhone.Text.Trim();
                        Session["Department"] = txtDepartment.Text.Trim();
                        Session["Office"] = txtOffice.Text.Trim();
                        Session["OfficeHours"] = txtOfficeHours.Text.Trim();
                        Session["Bio"] = txtBio.Text.Trim();

                        ShowMessage("Profile updated successfully!", "success");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating profile: " + ex.Message, "danger");
            }
        }

        protected void btnSavePreferences_Click(object sender, EventArgs e)
        {
            try
            {
                // Here you would typically save preferences to a database table
                // For now, we'll just show a success message
                ShowMessage("Preferences saved successfully!", "success");

                // You could store these in Session or a preferences table
                Session["DefaultView"] = ddlDefaultView.SelectedValue;
                Session["ItemsPerPage"] = ddlItemsPerPage.SelectedValue;
                Session["DateFormat"] = ddlDateFormat.SelectedValue;
                Session["TimeFormat"] = ddlTimeFormat.SelectedValue;
                Session["ShowCompleted"] = chkShowCompleted.Checked;
                Session["AutoSave"] = chkAutoSave.Checked;
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving preferences: " + ex.Message, "danger");
            }
        }

        protected void btnSaveNotifications_Click(object sender, EventArgs e)
        {
            try
            {
                // Here you would typically save notification settings to a database table
                // For now, we'll just show a success message
                ShowMessage("Notification settings saved successfully!", "success");

                // You could store these in Session or a preferences table
                Session["EmailNewSubmissions"] = chkEmailNewSubmissions.Checked;
                Session["EmailLateSubmissions"] = chkEmailLateSubmissions.Checked;
                Session["EmailGradeRequests"] = chkEmailGradeRequests.Checked;
                Session["EmailCourseUpdates"] = chkEmailCourseUpdates.Checked;
                Session["NotifyDueDates"] = chkNotifyDueDates.Checked;
                Session["NotifySystemUpdates"] = chkNotifySystemUpdates.Checked;
                Session["EmailFrequency"] = ddlEmailFrequency.SelectedValue;
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving notification settings: " + ex.Message, "danger");
            }
        }

        protected void btnSaveGrading_Click(object sender, EventArgs e)
        {
            try
            {
                // Here you would typically save grading preferences to a database table
                // For now, we'll just show a success message
                ShowMessage("Grading preferences saved successfully!", "success");

                // You could store these in Session or a preferences table
                Session["DefaultGradingScale"] = ddlDefaultGradingScale.SelectedValue;
                Session["LatePenalty"] = txtLatePenalty.Text;
                Session["AllowResubmissions"] = chkAllowResubmissions.Checked;
                Session["MaxResubmissions"] = txtMaxResubmissions.Text;
                Session["ShowRubrics"] = chkShowRubrics.Checked;
                Session["AnonymousGrading"] = chkAnonymousGrading.Checked;
                Session["FeedbackTemplate"] = txtFeedbackTemplate.Text;
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving grading preferences: " + ex.Message, "danger");
            }
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = "alert alert-" + type;
            pnlMessage.Visible = true;
        }
    }
}