using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Owen
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] != null)
            {
                lblUser.Text = Session["Username"].ToString();

                // Show/hide navigation based on user role
                string userRole = Session["Role"] != null ? Session["Role"].ToString() : null;
                switch (userRole)
                {
                    case "Admin":
                        pnlAdminMenu.Visible = true;
                        pnlTeacherMenu.Visible = false;
                        pnlStudentMenu.Visible = false;
                        break;
                    case "Teacher":
                        pnlAdminMenu.Visible = false;
                        pnlTeacherMenu.Visible = true;
                        pnlStudentMenu.Visible = false;
                        break;
                    case "Student":
                        pnlAdminMenu.Visible = false;
                        pnlTeacherMenu.Visible = false;
                        pnlStudentMenu.Visible = true;
                        break;
                    default:
                        // Hide all role-specific menus if role is not recognized
                        pnlAdminMenu.Visible = false;
                        pnlTeacherMenu.Visible = false;
                        pnlStudentMenu.Visible = false;
                        break;
                }
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}