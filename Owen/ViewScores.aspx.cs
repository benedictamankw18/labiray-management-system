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
    public partial class ViewScores : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadQuizScores();
                LoadAssignmentScores();
            }
        }

        private void LoadQuizScores()
        {
            int studentId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var scores = context.QuizAttempts
                    .Where(qa => qa.StudentId == studentId)
                    .Include("Quiz")
                    .Select(qa => new
                    {
                        QuizTitle = qa.Quiz.Title,
                        qa.Score,
                        qa.DateAttempted
                    })
                    .ToList();

                gvQuizScores.DataSource = scores;
                gvQuizScores.DataBind();
            }
        }

        private void LoadAssignmentScores()
        {
            int studentId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var scores = context.AssignmentSubmissions
                    .Where(s => s.StudentId == studentId && s.Score.HasValue)
                    .Include("Assignment")
                    .Select(s => new
                    {
                        AssignmentTitle = s.Assignment.Title,
                        s.Score,
                        s.DateSubmitted
                    })
                    .ToList();

                gvAssignmentScores.DataSource = scores;
                gvAssignmentScores.DataBind();
            }
        }
    }
}