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
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text; // In production, hash the password

            using (var context = new LMSDbContext())
            {
                var user = context.Users
                    .Include("Role")
                    .FirstOrDefault(u => u.Username == username && u.PasswordHash == password);

                if (user != null)
                {
                    Session["UserId"] = user.UserId;
                    Session["Username"] = user.Username;
                    Session["Role"] = user.Role.RoleName;

                    if (user.Role.RoleName == "Admin")
                        Response.Redirect("AdminDashboard.aspx");
                    else if (user.Role.RoleName == "Teacher")
                        Response.Redirect("TeacherDashboard.aspx");
                    else if (user.Role.RoleName == "Student")
                        Response.Redirect("StudentDashboard.aspx");
                }
                else
                {
                    lblError.Text = "Invalid username or password.";
                }
            }
        }
    }
}