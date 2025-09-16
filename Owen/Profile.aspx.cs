using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            int userId = (int)Session["UserId"];

            using (var context = new LMSDbContext())
            {
                var user = context.Users.Include("Role").FirstOrDefault(u => u.UserId == userId);
                if (user != null)
                {
                    txtUsername.Text = user.Username;
                    txtEmail.Text = user.Email;
                    lblRole.Text = user.Role != null ? user.Role.RoleName : "Unknown";

                    // Set account creation date (since we don't have this field, show current date as placeholder)
                    lblCreatedDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
                    lblLastLogin.Text = DateTime.Now.ToString("MMMM dd, yyyy 'at' hh:mm tt");
                }
                else
                {
                    Response.Redirect("Login.aspx");
                }
            }
        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            int userId = (int)Session["UserId"];

            using (var context = new LMSDbContext())
            {
                var user = context.Users.Find(userId);
                if (user != null)
                {
                    // Check if username is already taken by another user
                    var existingUser = context.Users.FirstOrDefault(u => u.Username == txtUsername.Text.Trim() && u.UserId != userId);
                    if (existingUser != null)
                    {
                        ShowMessage("Username is already taken. Please choose a different username.", "alert-danger");
                        return;
                    }

                    // Check if email is already taken by another user
                    var existingEmail = context.Users.FirstOrDefault(u => u.Email == txtEmail.Text.Trim() && u.UserId != userId);
                    if (existingEmail != null)
                    {
                        ShowMessage("Email is already registered. Please use a different email address.", "alert-danger");
                        return;
                    }

                    // Update basic information
                    user.Username = txtUsername.Text.Trim();
                    user.Email = txtEmail.Text.Trim();

                    // Handle password change
                    if (!string.IsNullOrEmpty(txtNewPassword.Text))
                    {
                        // In a real application, you should verify the current password first
                        // For now, we'll just update it if a new password is provided
                        if (txtNewPassword.Text.Length < 6)
                        {
                            ShowMessage("Password must be at least 6 characters long.", "alert-danger");
                            return;
                        }

                        if (txtNewPassword.Text != txtConfirmPassword.Text)
                        {
                            ShowMessage("New passwords do not match.", "alert-danger");
                            return;
                        }

                        // In production, hash the password
                        user.PasswordHash = txtNewPassword.Text;
                    }

                    try
                    {
                        context.SaveChanges();
                        ShowMessage("Profile updated successfully!", "alert-success");

                        // Update session username if it changed
                        Session["Username"] = user.Username;
                    }
                    catch (Exception)
                    {
                        ShowMessage("An error occurred while updating your profile. Please try again.", "alert-danger");
                    }
                }
                else
                {
                    ShowMessage("User not found. Please log in again.", "alert-danger");
                    Response.Redirect("Login.aspx");
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

        private void ShowMessage(string message, string cssClass)
        {
            lblMessage.Text = message;
            pnlMessage.CssClass = "alert " + cssClass;
            pnlMessage.Visible = true;
        }
    }
}