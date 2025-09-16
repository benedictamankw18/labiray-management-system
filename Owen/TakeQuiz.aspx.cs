using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Owen.Models;

namespace Owen
{
    public partial class TakeQuiz : System.Web.UI.Page
    {
        private List<Question> questions;
        private Dictionary<int, string> answers = new Dictionary<int, string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadQuizzes();
                ViewState["Answers"] = answers;
                // Ensure submit button is hidden initially
                btnSubmitQuiz.Visible = false;
                lblDebug.Visible = false;

                // Check if any quizzes are available
                if (ddlQuizzes.Items.Count <= 1) // Only the default "-- Select Quiz --" item
                {
                    lblDebug.Text = "Warning: No quizzes are available. You may not be enrolled in any courses with quizzes, or no quizzes have been created yet.";
                    lblDebug.Visible = true;
                    lblDebug.CssClass = "alert alert-warning";
                }
            }
            else
            {
                answers = (Dictionary<int, string>)ViewState["Answers"];
                // Restore questions from ViewState if it exists
                if (ViewState["Questions"] != null)
                {
                    questions = (List<Question>)ViewState["Questions"];
                    // Re-render the quiz on postback to restore RadioButtonList controls
                    if (questions.Any())
                    {
                        RenderQuiz();
                        btnSubmitQuiz.Visible = true;
                    }
                }
            }
        }

        private void LoadQuizzes()
        {
            try
            {
                int studentId = (int)Session["UserId"];

                using (var context = new LMSDbContext())
                {
                    // First check total quizzes in database
                    var totalQuizzes = context.Quizzes.Count();
                    lblDebug.Text += string.Format(" | Total quizzes in database: {0}", totalQuizzes);

                    var enrolledCourseIds = context.Enrollments
                        .Where(e => e.StudentId == studentId)
                        .Select(e => e.CourseId)
                        .ToList();

                    lblDebug.Text += string.Format(" | Found {0} enrolled courses", enrolledCourseIds.Count);

                    var quizzes = context.Quizzes
                        .Where(q => enrolledCourseIds.Contains(q.CourseId))
                        .ToList();

                    lblDebug.Text += string.Format(" | Found {0} available quizzes", quizzes.Count);

                    ddlQuizzes.DataSource = quizzes;
                    ddlQuizzes.DataTextField = "Title";
                    ddlQuizzes.DataValueField = "QuizId";
                    ddlQuizzes.DataBind();
                    ddlQuizzes.Items.Insert(0, new ListItem("-- Select Quiz --", "0"));

                    lblDebug.Text += string.Format(" | Dropdown now has {0} items", ddlQuizzes.Items.Count);
                }
            }
            catch (Exception ex)
            {
                lblDebug.Text = string.Format("Error loading quizzes: {0}", ex.Message);
                lblDebug.Visible = true;
            }
        }

        protected void ddlQuizzes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int quizId = int.Parse(ddlQuizzes.SelectedValue);
            if (quizId > 0)
            {
                // Check if student has already attempted this quiz
                int studentId = (int)Session["UserId"];
                using (var context = new LMSDbContext())
                {
                    var existingAttempt = context.QuizAttempts
                        .FirstOrDefault(a => a.QuizId == quizId && a.StudentId == studentId);

                    if (existingAttempt != null)
                    {
                        // Student has already attempted this quiz - show preview
                        LoadQuizPreview(quizId, existingAttempt.AttemptId);
                        return;
                    }
                }

                LoadQuiz(quizId);
            }
        }

        private void LoadQuiz(int quizId)
        {
            try
            {
                using (var context = new LMSDbContext())
                {
                    questions = context.Questions.Where(q => q.QuizId == quizId).ToList();

                    if (questions.Any())
                    {
                        RenderQuiz();
                        btnSubmitQuiz.Visible = true;
                        // Save questions to ViewState for UpdatePanel compatibility
                        ViewState["Questions"] = questions;
                    }
                    else
                    {
                        quizContainer.Controls.Clear();
                        quizContainer.Controls.Add(new Label { Text = "No questions found for this quiz.", CssClass = "alert alert-warning" });
                        btnSubmitQuiz.Visible = false;
                        ViewState["Questions"] = null;
                    }
                }
            }
            catch (Exception ex)
            {
                lblDebug.Text = string.Format("Error loading quiz: {0}", ex.Message);
                lblDebug.Visible = true;
                btnSubmitQuiz.Visible = false;
                ViewState["Questions"] = null;
            }
        }

        private void LoadQuizPreview(int quizId, int attemptId)
        {
            try
            {
                using (var context = new LMSDbContext())
                {
                    // Ensure QuizAttemptAnswers table exists
                    EnsureQuizAttemptAnswersTable(context);

                    questions = context.Questions.Where(q => q.QuizId == quizId).ToList();
                    var attempt = context.QuizAttempts.FirstOrDefault(a => a.AttemptId == attemptId);

                    // Try to get attempt answers, but handle case where table doesn't exist
                    List<QuizAttemptAnswer> attemptAnswers = new List<QuizAttemptAnswer>();
                    try
                    {
                        attemptAnswers = context.QuizAttemptAnswers.Where(aa => aa.AttemptId == attemptId).ToList();
                        lblDebug.Text += string.Format(" | Found {0} attempt answers", attemptAnswers.Count);
                    }
                    catch (Exception aaEx)
                    {
                        lblDebug.Text += string.Format(" | Warning: Could not load attempt answers: {0}", aaEx.Message);
                        // Continue with empty list - the preview will still show questions without highlighting previous answers
                    }


                    if (questions.Any())
                    {
                        RenderQuizPreview(questions, attempt, attemptAnswers);
                        btnSubmitQuiz.Visible = false;
                        // Save questions to ViewState for UpdatePanel compatibility
                        ViewState["Questions"] = questions;
                        ViewState["AttemptId"] = attemptId;
                    }
                    else
                    {
                        quizContainer.Controls.Clear();
                        quizContainer.Controls.Add(new Label { Text = "No questions found for this quiz.", CssClass = "alert alert-warning" });
                        btnSubmitQuiz.Visible = false;
                        ViewState["Questions"] = null;
                    }
                }
            }
            catch (Exception ex)
            {
                lblDebug.Text = string.Format("Error loading quiz preview: {0}", ex.Message);
                lblDebug.Visible = true;
                btnSubmitQuiz.Visible = false;
                ViewState["Questions"] = null;
            }
        }

        private void EnsureQuizAttemptAnswersTable(LMSDbContext context)
        {
            try
            {
                // First, try to create the table without foreign key constraints
                var sql = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='QuizAttemptAnswers' AND xtype='U')
                    BEGIN
                        CREATE TABLE [dbo].[QuizAttemptAnswers](
                            [AnswerId] [int] IDENTITY(1,1) NOT NULL,
                            [AttemptId] [int] NOT NULL,
                            [QuestionId] [int] NOT NULL,
                            [UserAnswer] [nvarchar](max) NULL,
                            [CorrectAnswer] [nvarchar](max) NULL,
                            CONSTRAINT [PK_dbo.QuizAttemptAnswers] PRIMARY KEY CLUSTERED ([AnswerId] ASC)
                        )
                    END";

                context.Database.ExecuteSqlCommand(sql);
                lblDebug.Text += " | QuizAttemptAnswers table created successfully";

                // Now try to add foreign key constraints if they don't exist
                try
                {
                    var fkSql = @"
                        IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dbo.QuizAttemptAnswers_dbo.QuizAttempts_AttemptId')
                        BEGIN
                            ALTER TABLE [dbo].[QuizAttemptAnswers] ADD CONSTRAINT [FK_dbo.QuizAttemptAnswers_dbo.QuizAttempts_AttemptId]
                            FOREIGN KEY([AttemptId]) REFERENCES [dbo].[QuizAttempts] ([AttemptId]) ON DELETE CASCADE
                        END

                        IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dbo.QuizAttemptAnswers_dbo.Questions_QuestionId')
                        BEGIN
                            ALTER TABLE [dbo].[QuizAttemptAnswers] ADD CONSTRAINT [FK_dbo.QuizAttemptAnswers_dbo.Questions_QuestionId]
                            FOREIGN KEY([QuestionId]) REFERENCES [dbo].[Questions] ([QuestionId]) ON DELETE CASCADE
                        END";

                    context.Database.ExecuteSqlCommand(fkSql);
                    lblDebug.Text += " | Foreign key constraints added";
                }
                catch (Exception fkEx)
                {
                    lblDebug.Text += string.Format(" | Warning: Could not add foreign key constraints: {0}", fkEx.Message);
                }
            }
            catch (Exception ex)
            {
                lblDebug.Text += string.Format(" | Error creating QuizAttemptAnswers table: {0}", ex.Message);
                // Try to see if the table already exists
                try
                {
                    var checkSql = "SELECT COUNT(*) FROM sysobjects WHERE name='QuizAttemptAnswers' AND xtype='U'";
                    var result = context.Database.SqlQuery<int>(checkSql).FirstOrDefault();
                    if (result > 0)
                    {
                        lblDebug.Text += " | Table already exists";
                    }
                }
                catch (Exception checkEx)
                {
                    lblDebug.Text += string.Format(" | Error checking table existence: {0}", checkEx.Message);
                }
            }
        }

        private void RenderQuiz()
        {
            quizContainer.Controls.Clear();
            lblDebug.Text += string.Format(" | Rendering {0} questions", questions.Count);

            foreach (var q in questions)
            {
                lblDebug.Text += string.Format(" | Question {0} text: '{1}'", q.QuestionId, q.Text ?? "NULL");
                lblDebug.Text += string.Format(" | Options: A='{0}' B='{1}' C='{2}' D='{3}'",
                    q.OptionA ?? "NULL", q.OptionB ?? "NULL", q.OptionC ?? "NULL", q.OptionD ?? "NULL");

                var panel = new Panel { CssClass = "card mb-3" };
                var body = new Panel { CssClass = "card-body" };

                var questionLabel = new Label { Text = q.Text ?? "Question text not available", CssClass = "mb-2" };
                body.Controls.Add(questionLabel);

                var rbl = new RadioButtonList { ID = string.Format("rbl{0}", q.QuestionId), CssClass = "mb-2" };
                if (!string.IsNullOrEmpty(q.OptionA)) rbl.Items.Add(new ListItem(q.OptionA, "A"));
                if (!string.IsNullOrEmpty(q.OptionB)) rbl.Items.Add(new ListItem(q.OptionB, "B"));
                if (!string.IsNullOrEmpty(q.OptionC)) rbl.Items.Add(new ListItem(q.OptionC, "C"));
                if (!string.IsNullOrEmpty(q.OptionD)) rbl.Items.Add(new ListItem(q.OptionD, "D"));

                lblDebug.Text += string.Format(" | Question {0}: {1} options", q.QuestionId, rbl.Items.Count);
                body.Controls.Add(rbl);
                panel.Controls.Add(body);
                quizContainer.Controls.Add(panel);
            }

            lblDebug.Text += string.Format(" | Total controls in container: {0}", quizContainer.Controls.Count);
        }

        private void RenderQuizPreview(List<Question> questions, QuizAttempt attempt, List<QuizAttemptAnswer> attemptAnswers)
        {
            quizContainer.Controls.Clear();

            // Add header with attempt information
            var headerPanel = new Panel { CssClass = "alert alert-info mb-3" };
            headerPanel.Controls.Add(new Label
            {
                Text = string.Format("<strong>Quiz Preview</strong><br/>Previous Score: {0}/{1}<br/>Date Attempted: {2}",
                    (int)attempt.Score, questions.Count, attempt.DateAttempted.ToString("g")),
                CssClass = "mb-0"
            });
            quizContainer.Controls.Add(headerPanel);

            lblDebug.Text += string.Format(" | Rendering preview for {0} questions", questions.Count);

            foreach (var q in questions)
            {
                var attemptAnswer = attemptAnswers.FirstOrDefault(aa => aa.QuestionId == q.QuestionId);

                var panel = new Panel { CssClass = "card mb-3" };
                var body = new Panel { CssClass = "card-body" };

                var questionLabel = new Label { Text = q.Text ?? "Question text not available", CssClass = "mb-2 font-weight-bold" };
                body.Controls.Add(questionLabel);

                // Show options with user's answer and correct answer highlighted
                var optionsPanel = new Panel { CssClass = "mb-2" };

                string[] options = { q.OptionA, q.OptionB, q.OptionC, q.OptionD };
                string[] optionLetters = { "A", "B", "C", "D" };

                for (int i = 0; i < options.Length; i++)
                {
                    if (!string.IsNullOrEmpty(options[i]))
                    {
                        var optionLabel = new Label();
                        string cssClass = "form-control-plaintext mb-1";

                        if (optionLetters[i] == (attemptAnswer != null ? attemptAnswer.UserAnswer : null) && optionLetters[i] == q.CorrectOption)
                        {
                            cssClass += " bg-success text-white"; // Correct answer that user selected
                            optionLabel.Text = string.Format("✓ {0}. {1} (Your answer - Correct)", optionLetters[i], options[i]);
                        }
                        else if (optionLetters[i] == (attemptAnswer != null ? attemptAnswer.UserAnswer : null))
                        {
                            cssClass += " bg-danger text-white"; // Wrong answer that user selected
                            optionLabel.Text = string.Format("✗ {0}. {1} (Your answer - Incorrect)", optionLetters[i], options[i]);
                        }
                        else if (optionLetters[i] == q.CorrectOption)
                        {
                            cssClass += " bg-success text-white"; // Correct answer that user didn't select
                            optionLabel.Text = string.Format("✓ {0}. {1} (Correct answer)", optionLetters[i], options[i]);
                        }
                        else
                        {
                            optionLabel.Text = string.Format("{0}. {1}", optionLetters[i], options[i]);
                        }

                        optionLabel.CssClass = cssClass;
                        optionsPanel.Controls.Add(optionLabel);
                    }
                }

                body.Controls.Add(optionsPanel);

                // Show user's answer and correct answer
                var answerPanel = new Panel { CssClass = "mt-2 p-2 bg-light" };
                var userAnswerText = (attemptAnswer != null ? attemptAnswer.UserAnswer : null) ?? "Not answered";
                var correctAnswerText = q.CorrectOption ?? "Not specified";

                answerPanel.Controls.Add(new Label
                {
                    Text = string.Format("<small><strong>Your Answer:</strong> {0} | <strong>Correct Answer:</strong> {1}</small>",
                        userAnswerText, correctAnswerText),
                    CssClass = "text-muted"
                });
                body.Controls.Add(answerPanel);

                panel.Controls.Add(body);
                quizContainer.Controls.Add(panel);
            }

            lblDebug.Text += string.Format(" | Preview rendered with {0} questions", questions.Count);
        }

        protected void btnSubmitQuiz_Click(object sender, EventArgs e)
        {

            // Check if questions exist
            if (questions == null)
            {
                lblDebug.Text = "Error: Questions list is null. Please select a quiz first.";
                return;
            }

            if (questions.Count == 0)
            {
                lblDebug.Text = "Error: No questions found in the selected quiz. The quiz might be empty.";
                return;
            }

            // Check if a quiz is selected
            if (ddlQuizzes.SelectedValue == "0" || string.IsNullOrEmpty(ddlQuizzes.SelectedValue))
            {
                lblDebug.Text = "Error: No quiz selected. Please select a quiz from the dropdown.";
                return;
            }

            // Check if user is logged in
            if (Session["UserId"] == null)
            {
                lblDebug.Text = "Error: User session expired. Please log in again.";
                Response.Redirect("Login.aspx");
                return;
            }

            lblDebug.Text += " | Processing quiz submission...";

            // Collect answers
            lblDebug.Text += " | Collecting answers from controls...";
            foreach (var q in questions)
            {
                var rbl = (RadioButtonList)quizContainer.FindControl(string.Format("rbl{0}", q.QuestionId));
                if (rbl != null)
                {
                    lblDebug.Text += string.Format(" | Found control rbl{0}, SelectedValue='{1}'", q.QuestionId, rbl.SelectedValue ?? "NULL");
                    if (!string.IsNullOrEmpty(rbl.SelectedValue))
                    {
                        answers[q.QuestionId] = rbl.SelectedValue;
                    }
                }
                else
                {
                    lblDebug.Text += string.Format(" | Control rbl{0} not found", q.QuestionId);
                }
            }

            foreach (var answer in answers)
            {
                lblDebug.Text += string.Format("Q{0}={1} ", answer.Key, answer.Value);
            }

            foreach (var q in questions)
            {
                lblDebug.Text += string.Format("Q{0}={1} ", q.QuestionId, q.CorrectOption ?? "NULL");
            }

            // Calculate score with detailed debugging
            decimal score = 0;
            lblDebug.Text += " | Scoring details: ";
            foreach (var q in questions)
            {
                bool hasAnswer = answers.ContainsKey(q.QuestionId);
                string userAnswer = hasAnswer ? answers[q.QuestionId] : "NO_ANSWER";
                string correctAnswer = q.CorrectOption ?? "NULL";
                bool isCorrect = hasAnswer && userAnswer == correctAnswer;

                lblDebug.Text += string.Format("Q{0}: User={1}, Correct={2}, Result={3} ",
                    q.QuestionId, userAnswer, correctAnswer, isCorrect ? "CORRECT" : "WRONG");

                if (isCorrect)
                {
                    score++;
                }
            }

            // Save attempt
            using (var context = new LMSDbContext())
            {
                var attempt = new QuizAttempt
                {
                    QuizId = int.Parse(ddlQuizzes.SelectedValue),
                    StudentId = (int)Session["UserId"],
                    Score = score,
                    DateAttempted = DateTime.Now
                };
                context.QuizAttempts.Add(attempt);
                context.SaveChanges();

                // Save individual question answers
                foreach (var q in questions)
                {
                    var userAnswer = answers.ContainsKey(q.QuestionId) ? answers[q.QuestionId] : null;
                    var attemptAnswer = new QuizAttemptAnswer
                    {
                        AttemptId = attempt.AttemptId,
                        QuestionId = q.QuestionId,
                        UserAnswer = userAnswer,
                        CorrectAnswer = q.CorrectOption
                    };
                    context.QuizAttemptAnswers.Add(attemptAnswer);
                }
                context.SaveChanges();
            }

            lblScore.Text = string.Format("Your score: {0}/{1}", (int)score, questions.Count);
            lblScore.Visible = true;
            btnSubmitQuiz.Visible = false;
            lblDebug.Text += " | Quiz submitted successfully!";

            // Clear questions from ViewState after successful submission
            ViewState["Questions"] = null;
            questions = null;
        }
    }
}