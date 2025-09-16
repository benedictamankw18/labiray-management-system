using System;
using System.Web.UI;

namespace Owen
{
    public partial class TestPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Write("TestPage loaded successfully at " + DateTime.Now.ToString());
        }
    }
}