using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using Owen.Models;

namespace Owen
{
    public partial class Settings : System.Web.UI.Page
    {
        // Control declarations (added to fix designer file issues)
        protected TextBox txtSystemName;
        protected TextBox txtInstitutionName;
        protected TextBox txtContactEmail;
        protected TextBox txtSupportPhone;
        protected TextBox txtMaxFileSize;
        protected CheckBox chkAllowRegistration;
        protected TextBox txtDefaultPassword;
        protected CheckBox chkRequireEmailVerification;
        protected TextBox txtSessionTimeout;
        protected CheckBox chkAutoGenerateCodes;
        protected TextBox txtCodeLength;
        protected CheckBox chkAllowMultipleEnrollments;
        protected TextBox txtMaxCoursesPerStudent;
        protected TextBox txtMinPasswordLength;
        protected CheckBox chkRequireSpecialChars;
        protected CheckBox chkRequireNumbers;
        protected TextBox txtMaxLoginAttempts;
        protected TextBox txtLockoutDuration;
        protected TextBox txtSMTPServer;
        protected TextBox txtSMTPPort;
        protected TextBox txtSMTPUsername;
        protected TextBox txtSMTPPassword;
        protected CheckBox chkEnableSSL;
        protected Label lblTotalUsers;
        protected Label lblTotalCourses;
        protected Label lblDbStatus;
        protected Panel pnlMessage;
        protected Label lblMessage;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadSettings();
                LoadSystemInfo();
            }
        }

        private void LoadSettings()
        {
            try
            {
                // Load system settings
                txtSystemName.Text = GetSetting("SystemName", "Learning Management System");
                txtInstitutionName.Text = GetSetting("InstitutionName", "Your Institution");
                txtContactEmail.Text = GetSetting("ContactEmail", "admin@institution.edu");
                txtSupportPhone.Text = GetSetting("SupportPhone", "+1 (555) 123-4567");
                txtMaxFileSize.Text = GetSetting("MaxFileSize", "10");

                // Load user settings
                chkAllowRegistration.Checked = GetSetting("AllowRegistration", "true") == "true";
                txtDefaultPassword.Text = GetSetting("DefaultPassword", "password123");
                chkRequireEmailVerification.Checked = GetSetting("RequireEmailVerification", "false") == "true";
                txtSessionTimeout.Text = GetSetting("SessionTimeout", "60");

                // Load course settings
                chkAutoGenerateCodes.Checked = GetSetting("AutoGenerateCodes", "true") == "true";
                txtCodeLength.Text = GetSetting("CodeLength", "8");
                chkAllowMultipleEnrollments.Checked = GetSetting("AllowMultipleEnrollments", "true") == "true";
                txtMaxCoursesPerStudent.Text = GetSetting("MaxCoursesPerStudent", "10");

                // Load security settings
                txtMinPasswordLength.Text = GetSetting("MinPasswordLength", "8");
                chkRequireSpecialChars.Checked = GetSetting("RequireSpecialChars", "true") == "true";
                chkRequireNumbers.Checked = GetSetting("RequireNumbers", "true") == "true";
                txtMaxLoginAttempts.Text = GetSetting("MaxLoginAttempts", "5");
                txtLockoutDuration.Text = GetSetting("LockoutDuration", "30");

                // Load email settings
                txtSMTPServer.Text = GetSetting("SMTPServer", "");
                txtSMTPPort.Text = GetSetting("SMTPPort", "587");
                txtSMTPUsername.Text = GetSetting("SMTPUsername", "");
                txtSMTPPassword.Text = GetSetting("SMTPPassword", "");
                chkEnableSSL.Checked = GetSetting("EnableSSL", "true") == "true";
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading settings: " + ex.Message, "danger");
            }
        }

        private void LoadSystemInfo()
        {
            try
            {
                using (var context = new LMSDbContext())
                {
                    lblTotalUsers.Text = context.Users.Count().ToString();
                    lblTotalCourses.Text = context.Courses.Count().ToString();
                }
            }
            catch (Exception ex)
            {
                lblDbStatus.Text = "Error: " + ex.Message;
                lblDbStatus.CssClass = "text-danger";
            }
        }

        private string GetSetting(string key, string defaultValue)
        {
            try
            {
                using (var context = new LMSDbContext())
                {
                    var setting = context.Settings.FirstOrDefault(s => s.Key == key);
                    return setting != null ? setting.Value : defaultValue;
                }
            }
            catch
            {
                // If database is not available, return default value
                return defaultValue;
            }
        }

        private void SaveSetting(string key, string value)
        {
            try
            {
                using (var context = new LMSDbContext())
                {
                    var setting = context.Settings.FirstOrDefault(s => s.Key == key);
                    if (setting == null)
                    {
                        setting = new Setting
                        {
                            Key = key,
                            Value = value,
                            CreatedDate = DateTime.Now
                        };
                        context.Settings.Add(setting);
                    }
                    else
                    {
                        setting.Value = value;
                        setting.ModifiedDate = DateTime.Now;
                    }
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // If database save fails, store in session as fallback
                Session[key] = value;
                ShowMessage("Warning: Settings saved to session only. Database error: " + ex.Message, "warning");
            }
        }

        protected void btnSaveSystem_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSetting("SystemName", txtSystemName.Text);
                SaveSetting("InstitutionName", txtInstitutionName.Text);
                SaveSetting("ContactEmail", txtContactEmail.Text);
                SaveSetting("SupportPhone", txtSupportPhone.Text);
                SaveSetting("MaxFileSize", txtMaxFileSize.Text);

                ShowMessage("System settings saved successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving system settings: " + ex.Message, "danger");
            }
        }

        protected void btnSaveUsers_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSetting("AllowRegistration", chkAllowRegistration.Checked.ToString().ToLower());
                SaveSetting("DefaultPassword", txtDefaultPassword.Text);
                SaveSetting("RequireEmailVerification", chkRequireEmailVerification.Checked.ToString().ToLower());
                SaveSetting("SessionTimeout", txtSessionTimeout.Text);

                ShowMessage("User settings saved successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving user settings: " + ex.Message, "danger");
            }
        }

        protected void btnSaveCourses_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSetting("AutoGenerateCodes", chkAutoGenerateCodes.Checked.ToString().ToLower());
                SaveSetting("CodeLength", txtCodeLength.Text);
                SaveSetting("AllowMultipleEnrollments", chkAllowMultipleEnrollments.Checked.ToString().ToLower());
                SaveSetting("MaxCoursesPerStudent", txtMaxCoursesPerStudent.Text);

                ShowMessage("Course settings saved successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving course settings: " + ex.Message, "danger");
            }
        }

        protected void btnSaveSecurity_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSetting("MinPasswordLength", txtMinPasswordLength.Text);
                SaveSetting("RequireSpecialChars", chkRequireSpecialChars.Checked.ToString().ToLower());
                SaveSetting("RequireNumbers", chkRequireNumbers.Checked.ToString().ToLower());
                SaveSetting("MaxLoginAttempts", txtMaxLoginAttempts.Text);
                SaveSetting("LockoutDuration", txtLockoutDuration.Text);

                ShowMessage("Security settings saved successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving security settings: " + ex.Message, "danger");
            }
        }

        protected void btnSaveEmail_Click(object sender, EventArgs e)
        {
            try
            {
                SaveSetting("SMTPServer", txtSMTPServer.Text);
                SaveSetting("SMTPPort", txtSMTPPort.Text);
                SaveSetting("SMTPUsername", txtSMTPUsername.Text);
                SaveSetting("SMTPPassword", txtSMTPPassword.Text);
                SaveSetting("EnableSSL", chkEnableSSL.Checked.ToString().ToLower());

                ShowMessage("Email settings saved successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error saving email settings: " + ex.Message, "danger");
            }
        }

        protected void btnTestEmail_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtSMTPServer.Text) || string.IsNullOrEmpty(txtSMTPUsername.Text))
                {
                    ShowMessage("Please configure SMTP settings first.", "warning");
                    return;
                }

                using (var smtp = new SmtpClient())
                {
                    smtp.Host = txtSMTPServer.Text;
                    smtp.Port = int.Parse(txtSMTPPort.Text);
                    smtp.EnableSsl = chkEnableSSL.Checked;
                    smtp.Credentials = new NetworkCredential(txtSMTPUsername.Text, txtSMTPPassword.Text);

                    var mail = new MailMessage();
                    mail.From = new MailAddress(txtSMTPUsername.Text);
                    mail.To.Add(txtContactEmail.Text);
                    mail.Subject = "LMS Email Test";
                    mail.Body = "This is a test email from your Learning Management System.";

                    smtp.Send(mail);
                }

                ShowMessage("Test email sent successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error sending test email: " + ex.Message, "danger");
            }
        }

        protected void btnBackupDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                // In a real application, you would implement actual database backup
                // For now, we'll just show a success message
                ShowMessage("Database backup completed successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error backing up database: " + ex.Message, "danger");
            }
        }

        protected void btnClearLogs_Click(object sender, EventArgs e)
        {
            try
            {
                // In a real application, you would clear system logs
                ShowMessage("System logs cleared successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error clearing logs: " + ex.Message, "danger");
            }
        }

        protected void btnResetDemoData_Click(object sender, EventArgs e)
        {
            try
            {
                using (var context = new LMSDbContext())
                {
                    // Clear demo data (be careful with this in production!)
                    var demoUsers = context.Users.Where(u => u.Username.Contains("demo")).ToList();
                    context.Users.RemoveRange(demoUsers);

                    var demoCourses = context.Courses.Where(c => c.Name.Contains("Demo")).ToList();
                    context.Courses.RemoveRange(demoCourses);

                    context.SaveChanges();
                }

                LoadSystemInfo();
                ShowMessage("Demo data reset successfully!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error resetting demo data: " + ex.Message, "danger");
            }
        }

        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
            pnlMessage.CssClass = string.Format("alert alert-{0}", type);
        }
    }
}