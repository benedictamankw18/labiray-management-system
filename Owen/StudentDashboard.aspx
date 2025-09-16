<%@ Page Title="Student Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StudentDashboard.aspx.cs" Inherits="Owen.StudentDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Student Dashboard</h2>
    <div class="row">
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Enroll in Course</h5>
                    <p class="card-text">Join courses using enrollment code.</p>
                    <a href="EnrollCourse.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Access Resources</h5>
                    <p class="card-text">Download shared files.</p>
                    <a href="ViewResources.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Submit Assignment</h5>
                    <p class="card-text">Upload your assignments.</p>
                    <a href="SubmitAssignment.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Take Quiz</h5>
                    <p class="card-text">Participate in quizzes.</p>
                    <a href="TakeQuiz.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
    </div>
    <div class="row mt-3">
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">View Scores</h5>
                    <p class="card-text">Check quiz and assignment scores.</p>
                    <a href="ViewScores.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">View Reports</h5>
                    <p class="card-text">View your progress reports.</p>
                    <a href="StudentReports.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Settings</h5>
                    <p class="card-text">Manage your settings.</p>
                    <a href="StudentSettings.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>