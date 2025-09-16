<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Owen.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Welcome Section -->
        <div class="row mb-4">
            <div class="col-12">
                <div class="card bgprimary text-white">
                    <div class="card-body">
                        <div class="row align-items-center">
                            <div class="col-md-8">
                                <h2 class="card-title mb-2">
                                    <i class="fas fa-graduation-cap me-2"></i>
                                    Welcome to Learning Management System
                                </h2>
                                <p class="card-text mb-0">
                                    <asp:Label ID="lblWelcomeMessage" runat="server"></asp:Label>
                                </p>
                            </div>
                            <div class="col-md-4 text-end">
                                <i class="fas fa-user-circle fa-3x opacity-50"></i>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Quick Stats Row -->
        <asp:Panel ID="StatsAdmin" CssClass="row mb-4" runat="server" Visible="false">
            <div class="col-md-3">
                <div class="card text-center">
                    <div class="card-body">
                        <i class="fas fa-users fa-2x text-primary mb-2"></i>
                        <h4 class="card-title mb-1">
                            <asp:Label ID="lblTotalUsers" runat="server" Text="0"></asp:Label>
                        </h4>
                        <p class="card-text text-muted">Total Users</p>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-center">
                    <div class="card-body">
                        <i class="fas fa-book fa-2x text-success mb-2"></i>
                        <h4 class="card-title mb-1">
                            <asp:Label ID="lblTotalCourses" runat="server" Text="0"></asp:Label>
                        </h4>
                        <p class="card-text text-muted">Total Courses</p>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-center">
                    <div class="card-body">
                        <i class="fas fa-question-circle fa-2x text-warning mb-2"></i>
                        <h4 class="card-title mb-1">
                            <asp:Label ID="lblTotalQuizzes" runat="server" Text="0"></asp:Label>
                        </h4>
                        <p class="card-text text-muted">Total Quizzes</p>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card text-center">
                    <div class="card-body">
                        <i class="fas fa-chart-line fa-2x text-info mb-2"></i>
                        <h4 class="card-title mb-1">
                            <asp:Label ID="lblTotalEnrollments" runat="server" Text="0"></asp:Label>
                        </h4>
                        <p class="card-text text-muted">Total Enrollments</p>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Admin Dashboard -->
        <asp:Panel ID="pnlAdminDashboard" runat="server" Visible="false">
            <div class="row">
                <div class="col-12">
                    <h3><i class="fas fa-cog me-2"></i>Administration Panel</h3>
                    <hr />
                </div>
            </div>
            <div class="row">
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-users fa-3x text-primary mb-3"></i>
                            <h5 class="card-title">User Management</h5>
                            <p class="card-text">Add, edit, and manage user accounts for teachers and students.</p>
                            <a href="AddUser.aspx" class="btn btn-primary">Manage Users</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-book fa-3x text-success mb-3"></i>
                            <h5 class="card-title">Course Management</h5>
                            <p class="card-text">Create and manage courses, assign teachers, and oversee enrollments.</p>
                            <a href="CreateCourse.aspx" class="btn btn-success">Manage Courses</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-chart-bar fa-3x text-warning mb-3"></i>
                            <h5 class="card-title">System Reports</h5>
                            <p class="card-text">Generate comprehensive reports on users, courses, and performance.</p>
                            <a href="Reports.aspx" class="btn btn-warning">View Reports</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-wrench fa-3x text-info mb-3"></i>
                            <h5 class="card-title">System Settings</h5>
                            <p class="card-text">Configure system-wide settings and preferences.</p>
                            <a href="Settings.aspx" class="btn btn-info">System Settings</a>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Teacher Dashboard -->
        <asp:Panel ID="pnlTeacherDashboard" runat="server" Visible="false">
            <div class="row">
                <div class="col-12">
                    <h3><i class="fas fa-chalkboard-teacher me-2"></i>Teaching Dashboard</h3>
                    <hr />
                </div>
            </div>
            <div class="row">
                <%-- <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-plus-circle fa-3x text-primary mb-3"></i>
                            <h5 class="card-title">Create Course</h5>
                            <p class="card-text">Design and create new courses for your students.</p>
                            <a href="CreateCourse.aspx" class="btn btn-primary">Create Course</a>
                        </div>
                    </div>
                </div> --%>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-question-circle fa-3x text-success mb-3"></i>
                            <h5 class="card-title">Create Quiz</h5>
                            <p class="card-text">Design quizzes and assessments for your courses.</p>
                            <a href="CreateQuiz.aspx" class="btn btn-success">Create Quiz</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-tasks fa-3x text-warning mb-3"></i>
                            <h5 class="card-title">Create Assignment</h5>
                            <p class="card-text">Assign tasks and projects to your students.</p>
                            <a href="CreateAssignment.aspx" class="btn btn-warning">Create Assignment</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-upload fa-3x text-info mb-3"></i>
                            <h5 class="card-title">Share Resources</h5>
                            <p class="card-text">Upload and share learning materials with students.</p>
                            <a href="UploadResource.aspx" class="btn btn-info">Upload Resources</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-chart-line fa-3x text-secondary mb-3"></i>
                            <h5 class="card-title">View Reports</h5>
                            <p class="card-text">Monitor student progress and course performance.</p>
                            <a href="TeacherReports.aspx" class="btn btn-secondary">View Reports</a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-key fa-3x text-dark mb-3"></i>
                            <h5 class="card-title">Enrollment Codes</h5>
                            <p class="card-text">Manage enrollment codes for your courses.</p>
                            <a href="ChangeEnrollmentCode.aspx" class="btn btn-dark">Manage Codes</a>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Student Dashboard -->
        <asp:Panel ID="pnlStudentDashboard" runat="server" Visible="false">
            <div class="row">
                <div class="col-12">
                    <h3><i class="fas fa-user-graduate me-2"></i>Learning Dashboard</h3>
                    <hr />
                </div>
            </div>
            <div class="row">
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-search-plus fa-3x text-primary mb-3"></i>
                            <h5 class="card-title">Browse Courses</h5>
                            <p class="card-text">Discover and enroll in available courses.</p>
                            <a href="Courses.aspx" class="btn btn-primary">Browse Courses</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-book-open fa-3x text-success mb-3"></i>
                            <h5 class="card-title">My Courses</h5>
                            <p class="card-text">Access your enrolled courses and materials.</p>
                            <a href="StudentDashboard.aspx" class="btn btn-success">My Courses</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-question-circle fa-3x text-warning mb-3"></i>
                            <h5 class="card-title">Take Quiz</h5>
                            <p class="card-text">Participate in course quizzes and assessments.</p>
                            <a href="TakeQuiz.aspx" class="btn btn-warning">Take Quiz</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-upload fa-3x text-info mb-3"></i>
                            <h5 class="card-title">Submit Assignment</h5>
                            <p class="card-text">Upload and submit your assignments.</p>
                            <a href="SubmitAssignment.aspx" class="btn btn-info">Submit Assignment</a>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-download fa-3x text-secondary mb-3"></i>
                            <h5 class="card-title">Access Resources</h5>
                            <p class="card-text">Download shared files and learning materials.</p>
                            <a href="ViewResources.aspx" class="btn btn-secondary">View Resources</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-chart-pie fa-3x text-dark mb-3"></i>
                            <h5 class="card-title">My Progress</h5>
                            <p class="card-text">View your scores and progress reports.</p>
                            <a href="StudentReports.aspx" class="btn btn-dark">View Progress</a>
                        </div>
                    </div>
                </div>
                <div class="col-md-3 mb-3">
                    <div class="card h-100">
                        <div class="card-body text-center">
                            <i class="fas fa-trophy fa-3x text-danger mb-3"></i>
                            <h5 class="card-title">View Scores</h5>
                            <p class="card-text">Check your quiz and assignment scores.</p>
                            <a href="ViewScores.aspx" class="btn btn-danger">View Scores</a>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Recent Activity Section -->
        <div class="row mt-4">
            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0"><i class="fas fa-clock me-2"></i>Recent Activity</h5>
                    </div>
                    <div class="card-body">
                        <asp:Panel ID="pnlRecentActivity" runat="server">
                            <div class="text-center text-muted">
                                <i class="fas fa-info-circle fa-2x mb-2"></i>
                                <p>Recent activity will be displayed here.</p>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>