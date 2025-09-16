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
    public partial class StudentReports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadReport();
            }
        }

        private void LoadReport()
        {
            // Validate session user ID
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int studentId;
            if (!int.TryParse(Session["UserId"].ToString(), out studentId))
            {
                Response.Redirect("Login.aspx");
                return;
            }

            using (var context = new LMSDbContext())
            {
                // Enrolled courses with related data
                var enrollments = context.Enrollments
                    .Where(e => e.StudentId == studentId)
                    .Include("Course")
                    .Include("Course.Quizzes")
                    .Include("Course.Quizzes.QuizAttempts")
                    .Include("Course.Assignments")
                    .Include("Course.Assignments.Submissions")
                    .ToList();

                // Enrolled courses display
                var courses = enrollments.Select(e => new
                {
                    e.Course.Name,
                    e.Course.Description,
                    e.DateEnrolled
                })
                    .ToList();

                gvCourses.DataSource = courses;
                gvCourses.DataBind();

                // Quiz stats per course - Calculate in memory after loading data
                var quizStats = enrollments.Select(e => new
                {
                    CourseName = e.Course.Name,
                    QuizzesTaken = CalculateQuizzesTaken(e.Course, studentId),
                    AverageScore = CalculateAverageScore(e.Course, studentId)
                })
                    .ToList();

                gvQuizStats.DataSource = quizStats;
                gvQuizStats.DataBind();

                // Assignment stats per course - Calculate in memory after loading data
                var assignmentStats = enrollments.Select(e => new
                {
                    CourseName = e.Course.Name,
                    AssignmentsSubmitted = CalculateAssignmentsSubmitted(e.Course, studentId),
                    AssignmentsGraded = CalculateAssignmentsGraded(e.Course, studentId)
                })
                    .ToList();

                gvAssignmentStats.DataSource = assignmentStats;
                gvAssignmentStats.DataBind();
            }
        }

        private int CalculateQuizzesTaken(Course course, int studentId)
        {
            try
            {
                if (course == null || course.Quizzes == null)
                    return 0;

                return course.Quizzes.Sum(q =>
                    q.QuizAttempts != null ?
                    q.QuizAttempts.Count(qa => qa.StudentId == studentId) : 0);
            }
            catch
            {
                return 0;
            }
        }

        private int CalculateAssignmentsSubmitted(Course course, int studentId)
        {
            try
            {
                if (course == null || course.Assignments == null)
                    return 0;

                return course.Assignments.Sum(a =>
                    a.Submissions != null ?
                    a.Submissions.Count(s => s.StudentId == studentId) : 0);
            }
            catch
            {
                return 0;
            }
        }

        private int CalculateAssignmentsGraded(Course course, int studentId)
        {
            try
            {
                if (course == null || course.Assignments == null)
                    return 0;

                return course.Assignments.Sum(a =>
                    a.Submissions != null ?
                    a.Submissions.Count(s => s.StudentId == studentId && s.Score.HasValue) : 0);
            }
            catch
            {
                return 0;
            }
        }

        private double CalculateAverageScore(Course course, int studentId)
        {
            try
            {
                if (course == null || course.Quizzes == null || !course.Quizzes.Any())
                    return 0.0;

                double totalScore = 0.0;
                int quizCount = 0;

                foreach (var quiz in course.Quizzes)
                {
                    if (quiz.QuizAttempts != null)
                    {
                        var studentAttempts = quiz.QuizAttempts.Where(qa => qa.StudentId == studentId).ToList();
                        if (studentAttempts.Any())
                        {
                            // Take the highest score for this quiz
                            var highestScore = studentAttempts.Max(qa => qa.Score);
                            totalScore += (double)highestScore;
                            quizCount++;
                        }
                    }
                }

                return quizCount > 0 ? Math.Round(totalScore / quizCount, 2) : 0.0;
            }
            catch
            {
                return 0.0;
            }
        }
    }
}