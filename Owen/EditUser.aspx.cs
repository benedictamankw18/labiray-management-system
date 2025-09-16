using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class EditUser : System.Web.UI.Page
    {
        private int userId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["userId"] != null && int.TryParse(Request.QueryString["userId"], out userId))
                {
                    LoadUser(userId);
                }
                else
                {
                    Response.Redirect("AddUser.aspx");
                }
            }
        }

        private void LoadUser(int id)
        {
            using (var context = new LMSDbContext())
            {
                var user = context.Users.Find(id);
                if (user != null && user.RoleId != 1) // Don't allow editing admin
                {
                    txtUsername.Text = user.Username;
                    txtEmail.Text = user.Email;
                    ddlRole.SelectedValue = user.RoleId.ToString();
                    userId = id;
                }
                else
                {
                    Response.Redirect("AddUser.aspx");
                }
            }
        }

        protected void btnUpdateUser_Click(object sender, EventArgs e)
        {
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
                    lblMessage.Text = "User updated successfully!";
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddUser.aspx");
        }
    }
}