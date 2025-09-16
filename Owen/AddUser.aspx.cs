using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class AddUser : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadUsers();
                // LoadCourses(); // Removed - ddlCourses control doesn't exist in current implementation
            }
        }

        private void LoadUsers()
        {
            using (var context = new LMSDbContext())
            {
                // Load all users except admin (RoleId != 1)
                var users = context.Users
                    .Where(u => u.RoleId != 1) // Exclude admin users
                    .Select(u => new
                    {
                        u.UserId,
                        u.Username,
                        u.Email,
                        u.PasswordHash,
                        u.RoleId,
                        RoleName = u.Role.RoleName
                    })
                    .ToList();

                gvUsers.DataSource = users;
                gvUsers.DataBind();

                // Show empty message if no users
                pnlEmpty.Visible = users.Count == 0;
            }
        }

        protected void gvUsers_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvUsers.EditIndex = e.NewEditIndex;
            LoadUsers();

            // Set the role dropdown value in edit mode
            GridViewRow row = gvUsers.Rows[e.NewEditIndex];
            DropDownList ddlRole = (DropDownList)row.FindControl("ddlRole");
            if (ddlRole != null)
            {
                using (var context = new LMSDbContext())
                {
                    int userId = Convert.ToInt32(gvUsers.DataKeys[e.NewEditIndex].Value);
                    var user = context.Users.Find(userId);
                    if (user != null)
                    {
                        ddlRole.SelectedValue = user.RoleId.ToString();
                    }
                }
            }
        }

        protected void gvUsers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvUsers.EditIndex = -1;
            LoadUsers();
        }

        protected void gvUsers_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvUsers.Rows[e.RowIndex];
            int userId = Convert.ToInt32(gvUsers.DataKeys[e.RowIndex].Value);

            TextBox txtUsername = (TextBox)row.FindControl("txtUsername");
            TextBox txtEmail = (TextBox)row.FindControl("txtEmail");
            TextBox txtPassword = (TextBox)row.FindControl("txtPassword");
            DropDownList ddlRole = (DropDownList)row.FindControl("ddlRole");

            using (var context = new LMSDbContext())
            {
                var user = context.Users.Find(userId);
                if (user != null && user.RoleId != 1) // Don't allow editing admin
                {
                    user.Username = txtUsername.Text.Trim();
                    user.Email = txtEmail.Text.Trim();

                    if (!string.IsNullOrEmpty(txtPassword.Text))
                    {
                        user.PasswordHash = txtPassword.Text; // Hash in production
                    }

                    user.RoleId = int.Parse(ddlRole.SelectedValue);

                    context.SaveChanges();
                    ShowMessage("User updated successfully!", "success");
                }
            }

            gvUsers.EditIndex = -1;
            LoadUsers();
        }

        protected void gvUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int userId = Convert.ToInt32(gvUsers.DataKeys[e.RowIndex].Value);
            DeleteUser(userId);
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // This method is kept for any additional commands if needed
        }

        private void DeleteUser(int userId)
        {
            using (var context = new LMSDbContext())
            {
                var user = context.Users.Find(userId);
                if (user != null && user.RoleId != 1) // Don't allow deleting admin
                {
                    // Remove related data first to maintain referential integrity
                    var enrollments = context.Enrollments.Where(en => en.StudentId == userId).ToList();
                    context.Enrollments.RemoveRange(enrollments);

                    var quizAttempts = context.QuizAttempts.Where(q => q.StudentId == userId).ToList();
                    context.QuizAttempts.RemoveRange(quizAttempts);

                    var submissions = context.AssignmentSubmissions.Where(s => s.StudentId == userId).ToList();
                    context.AssignmentSubmissions.RemoveRange(submissions);

                    var reports = context.Reports.Where(r => r.UserId == userId).ToList();
                    context.Reports.RemoveRange(reports);

                    // If user is a teacher, remove teacher assignments from courses
                    var courses = context.Courses.Where(c => c.TeacherId == userId).ToList();
                    foreach (var course in courses)
                    {
                        course.TeacherId = 1; // Assign to admin user (assuming admin has ID 1)
                    }

                    // Remove the user
                    context.Users.Remove(user);
                    context.SaveChanges();

                    ShowMessage("User deleted successfully!", "success");
                    LoadUsers(); // Refresh the users list
                }
            }
        }

        protected void btnAddNewRow_Click(object sender, EventArgs e)
        {
            pnlAddForm.Visible = true;
            btnAddNewRow.Visible = false;
        }

        protected void btnSaveNew_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewUsername.Text) || string.IsNullOrEmpty(txtNewEmail.Text) || string.IsNullOrEmpty(txtNewPassword.Text))
            {
                ShowMessage("Please fill in all required fields.", "warning");
                return;
            }

            using (var context = new LMSDbContext())
            {
                var user = new User
                {
                    Username = txtNewUsername.Text.Trim(),
                    Email = txtNewEmail.Text.Trim(),
                    PasswordHash = txtNewPassword.Text, // Hash in production
                    RoleId = int.Parse(ddlNewRole.SelectedValue)
                };

                context.Users.Add(user);
                context.SaveChanges();

                ShowMessage("User added successfully!", "success");

                // Clear form and hide it
                ClearNewUserForm();
                pnlAddForm.Visible = false;
                btnAddNewRow.Visible = true;

                LoadUsers(); // Refresh the users list
            }
        }

        protected void btnCancelNew_Click(object sender, EventArgs e)
        {
            ClearNewUserForm();
            pnlAddForm.Visible = false;
            btnAddNewRow.Visible = true;
        }

        private void ClearNewUserForm()
        {
            txtNewUsername.Text = "";
            txtNewEmail.Text = "";
            txtNewPassword.Text = "";
            ddlNewRole.SelectedIndex = 0;
        }

        // Legacy methods for backward compatibility (can be removed if not needed)
        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            // divCourses.Visible = ddlRole.SelectedValue == "2"; // Teacher - control no longer exists
        }

        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            // This method is kept for backward compatibility but is now replaced by the inline form
            if (!string.IsNullOrEmpty(txtUsername.Text))
            {
                using (var context = new LMSDbContext())
                {
                    var user = new User
                    {
                        Username = txtUsername.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        PasswordHash = txtPassword.Text, // Hash in production
                        RoleId = 2 // Default to Teacher role since ddlRole doesn't exist
                    };

                    context.Users.Add(user);
                    context.SaveChanges();

                    // Course assignment functionality removed - ddlCourses control doesn't exist
                    // if (ddlRole.SelectedValue == "2" && ddlCourses.SelectedValue != "")
                    // {
                    //     var course = context.Courses.Find(int.Parse(ddlCourses.SelectedValue));
                    //     if (course != null)
                    //     {
                    //         course.TeacherId = user.UserId;
                    //         context.SaveChanges();
                    //     }
                    // }

                    lblMessage.Text = "User added successfully!";
                    ClearForm();
                    LoadUsers(); // Refresh the users list
                }
            }
        }

        private void ClearForm()
        {
            txtUsername.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            // ddlRole.SelectedIndex = 0; // Control no longer exists
            // divCourses.Visible = false; // Control no longer exists
        }

        private void ShowMessage(string message, string type)
        {
            pnlMessage.Visible = true;
            lblMessage.Text = message;
            pnlMessage.CssClass = string.Format("alert alert-{0}", type);
        }
    }
}