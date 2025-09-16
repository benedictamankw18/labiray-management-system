using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using Owen.Models;
using System.Data.SqlClient;

namespace Owen
{
    public class DatabaseInitializer : CreateDatabaseIfNotExists<LMSDbContext>
    {
        public void SeedDatabase(LMSDbContext context)
        {
            Seed(context);
        }

        protected override void Seed(LMSDbContext context)
        {
            // Seed roles
            var roles = new List<Role>
            {
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Teacher" },
                new Role { RoleId = 3, RoleName = "Student" }
            };
            context.Roles.AddRange(roles);

            // Seed admin user
            var admin = new User
            {
                Username = "admin",
                PasswordHash = "admin123", // Change in production
                Email = "admin@lms.com",
                RoleId = 1
            };
            context.Users.Add(admin);

            // Seed teacher user
            var teacher = new User
            {
                Username = "teacher1",
                PasswordHash = "teacher123",
                Email = "teacher@lms.com",
                RoleId = 2
            };
            context.Users.Add(teacher);

            // Seed student user
            var student = new User
            {
                Username = "student1",
                PasswordHash = "student123",
                Email = "student@lms.com",
                RoleId = 3
            };
            context.Users.Add(student);

            context.SaveChanges();

            // Seed sample courses
            var courses = new List<Course>
            {
                new Course
                {
                    Name = "Introduction to Programming",
                    Description = "Learn the fundamentals of programming with C# and .NET framework. This course covers basic concepts, data types, control structures, and object-oriented programming principles.",
                    EnrollmentCode = "PROG101",
                    TeacherId = teacher.UserId
                },
                new Course
                {
                    Name = "Web Development Fundamentals",
                    Description = "Master the basics of web development including HTML, CSS, JavaScript, and ASP.NET. Build responsive websites and web applications from scratch.",
                    EnrollmentCode = "WEB101",
                    TeacherId = teacher.UserId
                },
                new Course
                {
                    Name = "Database Design and SQL",
                    Description = "Learn database design principles, normalization, and SQL querying. Work with relational databases and understand data modeling concepts.",
                    EnrollmentCode = "DB101",
                    TeacherId = teacher.UserId
                },
                new Course
                {
                    Name = "Advanced C# Programming",
                    Description = "Take your C# skills to the next level with advanced topics including LINQ, async programming, delegates, and design patterns.",
                    EnrollmentCode = "PROG201",
                    TeacherId = teacher.UserId
                },
                new Course
                {
                    Name = "ASP.NET MVC Development",
                    Description = "Build dynamic web applications using ASP.NET MVC framework. Learn routing, controllers, views, and model binding.",
                    EnrollmentCode = "MVC101",
                    TeacherId = teacher.UserId
                }
            };
            context.Courses.AddRange(courses);

            context.SaveChanges();

            // Seed default settings
            var defaultSettings = new List<Setting>
            {
                new Setting { Key = "SystemName", Value = "Learning Management System", Description = "Name of the system", CreatedDate = DateTime.Now },
                new Setting { Key = "InstitutionName", Value = "Your Institution", Description = "Name of the institution", CreatedDate = DateTime.Now },
                new Setting { Key = "ContactEmail", Value = "admin@institution.edu", Description = "Contact email address", CreatedDate = DateTime.Now },
                new Setting { Key = "SupportPhone", Value = "+1 (555) 123-4567", Description = "Support phone number", CreatedDate = DateTime.Now },
                new Setting { Key = "MaxFileSize", Value = "10", Description = "Maximum file upload size in MB", CreatedDate = DateTime.Now },
                new Setting { Key = "AllowRegistration", Value = "true", Description = "Allow student self-registration", CreatedDate = DateTime.Now },
                new Setting { Key = "DefaultPassword", Value = "password123", Description = "Default password for new users", CreatedDate = DateTime.Now },
                new Setting { Key = "RequireEmailVerification", Value = "false", Description = "Require email verification for new users", CreatedDate = DateTime.Now },
                new Setting { Key = "SessionTimeout", Value = "60", Description = "Session timeout in minutes", CreatedDate = DateTime.Now },
                new Setting { Key = "AutoGenerateCodes", Value = "true", Description = "Auto-generate enrollment codes", CreatedDate = DateTime.Now },
                new Setting { Key = "CodeLength", Value = "8", Description = "Length of enrollment codes", CreatedDate = DateTime.Now },
                new Setting { Key = "AllowMultipleEnrollments", Value = "true", Description = "Allow multiple course enrollments", CreatedDate = DateTime.Now },
                new Setting { Key = "MaxCoursesPerStudent", Value = "10", Description = "Maximum courses per student", CreatedDate = DateTime.Now },
                new Setting { Key = "MinPasswordLength", Value = "8", Description = "Minimum password length", CreatedDate = DateTime.Now },
                new Setting { Key = "RequireSpecialChars", Value = "true", Description = "Require special characters in passwords", CreatedDate = DateTime.Now },
                new Setting { Key = "RequireNumbers", Value = "true", Description = "Require numbers in passwords", CreatedDate = DateTime.Now },
                new Setting { Key = "MaxLoginAttempts", Value = "5", Description = "Maximum login attempts before lockout", CreatedDate = DateTime.Now },
                new Setting { Key = "LockoutDuration", Value = "30", Description = "Account lockout duration in minutes", CreatedDate = DateTime.Now },
                new Setting { Key = "EnableSSL", Value = "true", Description = "Enable SSL for email", CreatedDate = DateTime.Now },
                new Setting { Key = "SMTPPort", Value = "587", Description = "SMTP port number", CreatedDate = DateTime.Now }
            };
            context.Settings.AddRange(defaultSettings);

            context.SaveChanges();
        }
    }

    public class CustomDatabaseInitializer : IDatabaseInitializer<LMSDbContext>
    {
        public void InitializeDatabase(LMSDbContext context)
        {
            // Always try to create the QuizAttemptAnswers table if it doesn't exist
            var sql = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='QuizAttemptAnswers' AND xtype='U')
                BEGIN
                    CREATE TABLE [dbo].[QuizAttemptAnswers](
                        [AnswerId] [int] IDENTITY(1,1) NOT NULL,
                        [AttemptId] [int] NOT NULL,
                        [QuestionId] [int] NOT NULL,
                        [UserAnswer] [nvarchar](max) NULL,
                        [CorrectAnswer] [nvarchar](max) NULL,
                        CONSTRAINT [PK_dbo.QuizAttemptAnswers] PRIMARY KEY CLUSTERED ([AnswerId] ASC),
                        CONSTRAINT [FK_dbo.QuizAttemptAnswers_dbo.QuizAttempts_AttemptId] FOREIGN KEY([AttemptId]) REFERENCES [dbo].[QuizAttempts] ([AttemptId]) ON DELETE CASCADE,
                        CONSTRAINT [FK_dbo.QuizAttemptAnswers_dbo.Questions_QuestionId] FOREIGN KEY([QuestionId]) REFERENCES [dbo].[Questions] ([QuestionId]) ON DELETE CASCADE
                    )
                END";

            try
            {
                context.Database.ExecuteSqlCommand(sql);
                System.Diagnostics.Debug.WriteLine("QuizAttemptAnswers table creation attempted successfully");
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the initialization
                System.Diagnostics.Debug.WriteLine("Error creating QuizAttemptAnswers table: " + ex.Message);
            }

            // Also ensure the database is created if it doesn't exist
            try
            {
                if (!context.Database.Exists())
                {
                    context.Database.Create();
                    // Seed the database
                    var seeder = new DatabaseInitializer();
                    seeder.SeedDatabase(context);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in database initialization: " + ex.Message);
            }
        }
    }
}