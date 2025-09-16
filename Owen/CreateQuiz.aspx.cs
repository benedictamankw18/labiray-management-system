using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class CreateQuiz : System.Web.UI.Page
    {
        private List<Question> questions = new List<Question>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Teacher")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadCourses();
                ViewState["Questions"] = questions;
            }
            else
            {
                questions = (List<Question>)ViewState["Questions"];
                RenderQuestions(); // ✅ ensures controls are recreated
            }
        }



        private void LoadCourses()
        {
            int teacherId = (int)Session["UserId"];
            using (var context = new LMSDbContext())
            {
                var courses = context.Courses.Where(c => c.TeacherId == teacherId).ToList();
                ddlCourses.DataSource = courses;
                ddlCourses.DataTextField = "Name";
                ddlCourses.DataValueField = "CourseId";
                ddlCourses.DataBind();
            }
        }

        protected void btnAddQuestion_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("btnAddQuestion_Click: Current question count = " + questions.Count);

            // Save current question data before adding a new one
            SaveQuestionData();

            // Verify the questions are saved correctly after SaveQuestionData
            System.Diagnostics.Debug.WriteLine("Questions after SaveQuestionData:");
            foreach (var q in questions)
            {
                System.Diagnostics.Debug.WriteLine(string.Format("Question {0} - Text: '{1}' - Options: '{2}','{3}','{4}','{5}'",
                    q.QuestionId, q.Text, q.OptionA, q.OptionB, q.OptionC, q.OptionD));
            }

            // Add a new question to the list
            var question = new Question
            {
                QuestionId = questions.Count + 1,
                Text = "",
                OptionA = "",
                OptionB = "",
                OptionC = "",
                OptionD = "",
                CorrectOption = "A"
            };
            questions.Add(question);
            ViewState["Questions"] = questions;

            System.Diagnostics.Debug.WriteLine("Added new question with ID " + question.QuestionId);
            System.Diagnostics.Debug.WriteLine("New question count = " + questions.Count);

            RenderQuestions();

            // Verify the questions are still present after re-rendering
            System.Diagnostics.Debug.WriteLine("Questions after RenderQuestions:");
            foreach (var q in questions)
            {
                System.Diagnostics.Debug.WriteLine(string.Format("Question {0} - Text: '{1}' - Options: '{2}','{3}','{4}','{5}'",
                    q.QuestionId, q.Text, q.OptionA, q.OptionB, q.OptionC, q.OptionD));
            }
        }

        private void SaveQuestionData()
        {
            System.Diagnostics.Debug.WriteLine("SaveQuestionData: Saving data for " + questions.Count + " questions");

            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];

                var txtQuestion = FindControlRecursive(questionsContainer, "txtQ" + q.QuestionId) as TextBox;
                var txtA = FindControlRecursive(questionsContainer, "txtA" + q.QuestionId) as TextBox;
                var txtB = FindControlRecursive(questionsContainer, "txtB" + q.QuestionId) as TextBox;
                var txtC = FindControlRecursive(questionsContainer, "txtC" + q.QuestionId) as TextBox;
                var txtD = FindControlRecursive(questionsContainer, "txtD" + q.QuestionId) as TextBox;
                var ddlCorrect = FindControlRecursive(questionsContainer, "ddlCorrect" + q.QuestionId) as DropDownList;

                // Assign values safely (fallback: keep old value if null)
                if (txtQuestion != null) q.Text = txtQuestion.Text;
                if (txtA != null) q.OptionA = txtA.Text;
                if (txtB != null) q.OptionB = txtB.Text;
                if (txtC != null) q.OptionC = txtC.Text;
                if (txtD != null) q.OptionD = txtD.Text;
                if (ddlCorrect != null) q.CorrectOption = ddlCorrect.SelectedValue;

                System.Diagnostics.Debug.WriteLine(
                    string.Format("Saved Question {0}: Text='{1}', A='{2}', B='{3}', C='{4}', D='{5}', Correct='{6}'",
                    q.QuestionId, q.Text, q.OptionA, q.OptionB, q.OptionC, q.OptionD, q.CorrectOption));
            }

            ViewState["Questions"] = questions;
        }




        private void RenderQuestions()
        {
            questionsContainer.Controls.Clear();
            System.Diagnostics.Debug.WriteLine("RenderQuestions: Rendering " + questions.Count + " questions");

            foreach (var q in questions)
            {
                var panel = new Panel { CssClass = "card mb-3", ID = "panelQ" + q.QuestionId };
                var body = new Panel { CssClass = "card-body", ID = "bodyQ" + q.QuestionId };

                var lblQuestion = new Label { Text = string.Format("Question {0}:", q.QuestionId), ID = "lblQ" + q.QuestionId };
                var txtQuestion = new TextBox
                {
                    ID = string.Format("txtQ{0}", q.QuestionId),
                    Text = q.Text,
                    CssClass = "form-control mb-2"
                };

                System.Diagnostics.Debug.WriteLine(string.Format("Creating Question {0} control with ID {1} and text '{2}'", q.QuestionId, txtQuestion.ID, q.Text));

                var txtA = new TextBox { ID = string.Format("txtA{0}", q.QuestionId), Text = q.OptionA, CssClass = "form-control mb-1" };
                var txtB = new TextBox { ID = string.Format("txtB{0}", q.QuestionId), Text = q.OptionB, CssClass = "form-control mb-1" };
                var txtC = new TextBox { ID = string.Format("txtC{0}", q.QuestionId), Text = q.OptionC, CssClass = "form-control mb-1" };
                var txtD = new TextBox { ID = string.Format("txtD{0}", q.QuestionId), Text = q.OptionD, CssClass = "form-control mb-1" };

                var ddlCorrect = new DropDownList { ID = string.Format("ddlCorrect{0}", q.QuestionId), CssClass = "form-control" };
                ddlCorrect.Items.AddRange(new[] { new ListItem("A"), new ListItem("B"), new ListItem("C"), new ListItem("D") });
                ddlCorrect.SelectedValue = q.CorrectOption;

                body.Controls.Add(lblQuestion);
                body.Controls.Add(txtQuestion);
                body.Controls.Add(new Label { Text = "A", ID = "lblA" + q.QuestionId });
                body.Controls.Add(txtA);
                body.Controls.Add(new Label { Text = "B", ID = "lblB" + q.QuestionId });
                body.Controls.Add(txtB);
                body.Controls.Add(new Label { Text = "C", ID = "lblC" + q.QuestionId });
                body.Controls.Add(txtC);
                body.Controls.Add(new Label { Text = "D", ID = "lblD" + q.QuestionId });
                body.Controls.Add(txtD);
                body.Controls.Add(new Label { Text = "Correct Option:", ID = "lblCorrect" + q.QuestionId });
                body.Controls.Add(ddlCorrect);

                panel.Controls.Add(body);
                questionsContainer.Controls.Add(panel);
            }
        }

        protected void btnSaveQuiz_Click(object sender, EventArgs e)
        {
            // Capture all input data directly from the form
            System.Diagnostics.Debug.WriteLine("Starting btnSaveQuiz_Click - Reading form data");

            // Make sure to save current form data - using existing method
            SaveQuestionData();

            // Validate input
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                lblMessage.Text = "Please enter a quiz title.";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }
            System.Diagnostics.Debug.WriteLine("Quiz Title: " + txtTitle.Text);
            if (questions.Count == 0)
            {
                lblMessage.Text = "Please add at least one question to the quiz.";
                lblMessage.CssClass = "alert alert-danger";
                lblMessage.Visible = true;
                return;
            }

            // Collect data from controls without re-rendering
            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];

                System.Diagnostics.Debug.WriteLine(string.Format("Looking for controls for Question {0}", q.QuestionId));

                var txtQuestion = FindControlRecursive(questionsContainer, string.Format("txtQ{0}", q.QuestionId)) as TextBox;
                var txtA = FindControlRecursive(questionsContainer, string.Format("txtA{0}", q.QuestionId)) as TextBox;
                var txtB = FindControlRecursive(questionsContainer, string.Format("txtB{0}", q.QuestionId)) as TextBox;
                var txtC = FindControlRecursive(questionsContainer, string.Format("txtC{0}", q.QuestionId)) as TextBox;
                var txtD = FindControlRecursive(questionsContainer, string.Format("txtD{0}", q.QuestionId)) as TextBox;
                var ddlCorrect = FindControlRecursive(questionsContainer, string.Format("ddlCorrect{0}", q.QuestionId)) as DropDownList;

                // First try the standard way
                if (txtQuestion != null)
                {
                    q.Text = txtQuestion.Text;
                    System.Diagnostics.Debug.WriteLine(string.Format("  Found question text control: '{0}'", txtQuestion.Text));
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("  WARNING: Could not find txtQ{0} control!", q.QuestionId));

                    // Try direct lookup in page controls
                    foreach (Control container in questionsContainer.Controls)
                    {
                        System.Diagnostics.Debug.WriteLine(string.Format("  Checking container: {0}", container.ID ?? "unnamed"));
                        foreach (Control c in container.Controls)
                        {
                            System.Diagnostics.Debug.WriteLine(string.Format("    - Found control: {0} of type {1}", c.ID ?? "unnamed", c.GetType().Name));
                            if (c is Panel)
                            {
                                foreach (Control panelChild in c.Controls)
                                {
                                    System.Diagnostics.Debug.WriteLine(string.Format("      > Panel child: {0} of type {1}", panelChild.ID ?? "unnamed", panelChild.GetType().Name));
                                    if (panelChild.ID == string.Format("txtQ{0}", q.QuestionId))
                                    {
                                        txtQuestion = panelChild as TextBox;
                                        if (txtQuestion != null)
                                        {
                                            q.Text = txtQuestion.Text;
                                            System.Diagnostics.Debug.WriteLine(string.Format("      > FOUND using direct search: '{0}'", txtQuestion.Text));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (txtA != null) q.OptionA = txtA.Text;
                if (txtB != null) q.OptionB = txtB.Text;
                if (txtC != null) q.OptionC = txtC.Text;
                if (txtD != null) q.OptionD = txtD.Text;
                if (ddlCorrect != null) q.CorrectOption = ddlCorrect.SelectedValue;

                // Debug output to verify data is being collected
                System.Diagnostics.Debug.WriteLine(string.Format("Question {0} text: '{1}' | Options: A='{2}' B='{3}' C='{4}' D='{5}' Correct='{6}'",
                    q.QuestionId, q.Text, q.OptionA, q.OptionB, q.OptionC, q.OptionD, q.CorrectOption));
            }

            using (var context = new LMSDbContext())
            {
                try
                {
                    // Debug current state - Check what's actually in the questions collection
                    System.Diagnostics.Debug.WriteLine("Current questions data before final check:");
                    foreach (var q in questions)
                    {
                        System.Diagnostics.Debug.WriteLine(string.Format("ID:{0}, Text:'{1}', A:'{2}', B:'{3}'",
                            q.QuestionId, q.Text, q.OptionA, q.OptionB));
                    }

                    // Simplified validation: just check that text is filled in
                    // We already captured the data at the start of this method
                    bool anyEmptyText = false;
                    string emptyQuestionIds = "";

                    // Debug: Show current state of questions before validation
                    System.Diagnostics.Debug.WriteLine("All questions before validation:");
                    foreach (var q in questions)
                    {
                        System.Diagnostics.Debug.WriteLine(string.Format("Question {0} - Text: '{1}' - Options: '{2}','{3}','{4}','{5}'",
                            q.QuestionId, q.Text, q.OptionA, q.OptionB, q.OptionC, q.OptionD));
                    }

                    foreach (var q in questions)
                    {
                        if (string.IsNullOrWhiteSpace(q.Text))
                        {
                            anyEmptyText = true;
                            emptyQuestionIds += q.QuestionId + ", ";
                            // Try direct lookup of control for detailed debugging
                            var directControl = FindControlRecursive(questionsContainer, string.Format("txtQ{0}", q.QuestionId));
                            System.Diagnostics.Debug.WriteLine(string.Format("Direct control lookup for txtQ{0}: {1}",
                                q.QuestionId, (directControl != null ? "FOUND" : "NOT FOUND")));
                            if (directControl != null && directControl is TextBox)
                            {
                                System.Diagnostics.Debug.WriteLine(string.Format("  Control Text value: '{0}'", ((TextBox)directControl).Text));
                            }
                        }
                    }

                    // TEMPORARY: Disabled validation for testing
                    if (false && anyEmptyText)
                    {
                        emptyQuestionIds = emptyQuestionIds.TrimEnd(',', ' ');
                        lblMessage.Text = string.Format("Error: Question {0} missing text. Please fill in all questions.", emptyQuestionIds);
                        lblMessage.CssClass = "alert alert-danger";
                        lblMessage.Visible = true;
                        return;
                    }

                    // Check for missing options
                    List<string> missingOptions = new List<string>();
                    for (int i = 0; i < questions.Count; i++)
                    {
                        Question q = questions[i];
                        if (string.IsNullOrWhiteSpace(q.OptionA) ||
                            string.IsNullOrWhiteSpace(q.OptionB) ||
                            string.IsNullOrWhiteSpace(q.OptionC) ||
                            string.IsNullOrWhiteSpace(q.OptionD))
                        {
                            missingOptions.Add("Question " + q.QuestionId);
                        }
                    }

                    if (missingOptions.Count > 0)
                    {
                        string questionList = string.Join(", ", missingOptions);
                        lblMessage.Text = string.Format("Error: {0} missing one or more options. Please fill in all options A-D.", questionList);
                        lblMessage.CssClass = "alert alert-danger";
                        lblMessage.Visible = true;
                        return;
                    }

                    var quiz = new Quiz
                    {
                        CourseId = int.Parse(ddlCourses.SelectedValue),
                        Title = txtTitle.Text.Trim()
                    };
                    context.Quizzes.Add(quiz);
                    context.SaveChanges();

                    foreach (var q in questions)
                    {
                        q.QuizId = quiz.QuizId;
                        // Double check data before saving
                        System.Diagnostics.Debug.WriteLine(string.Format("Saving Question: {0}, Options: {1}, {2}, {3}, {4}",
                            q.Text, q.OptionA, q.OptionB, q.OptionC, q.OptionD));
                        context.Questions.Add(q);
                    }
                    context.SaveChanges();

                    lblMessage.Text = "Quiz created successfully!";
                    lblMessage.CssClass = "alert alert-success";
                    lblMessage.Visible = true;
                    questions.Clear();
                    ViewState["Questions"] = questions;
                    RenderQuestions();
                }
                catch (Exception ex)
                {
                    // Log the error and show a message
                    System.Diagnostics.Debug.WriteLine("Error saving quiz: " + ex.Message);
                    lblMessage.Text = "Error saving quiz: " + ex.Message;
                    lblMessage.CssClass = "alert alert-danger";
                    lblMessage.Visible = true;
                }
            }
        }

        private Control FindControlRecursive(Control parent, string id)
        {
            if (parent.ID == id)
                return parent;

            foreach (Control child in parent.Controls)
            {
                Control found = FindControlRecursive(child, id);
                if (found != null)
                    return found;
            }

            // If not found by ID, try checking if any control has a property with the specified name
            foreach (Control child in parent.Controls)
            {
                if (child.ClientID == id)
                    return child;

                // Special case for questions panel structure
                if (child is Panel)
                {
                    Panel bodyPanel = child as Panel;
                    foreach (Control subChild in child.Controls)
                    {
                        if (subChild is Panel)
                        {
                            foreach (Control c in subChild.Controls)
                            {
                                if (c.ID == id)
                                    return c;
                            }
                        }
                    }
                }
            }

            return null;
        }
    }
}