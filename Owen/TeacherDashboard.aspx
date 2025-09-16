<%@ Page Title="Teacher Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TeacherDashboard.aspx.cs" Inherits="Owen.TeacherDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Teacher Dashboard</h2>
    <div class="row">
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Change Enrollment Code</h5>
                    <p class="card-text">Update enrollment codes for your courses.</p>
                    <a href="ChangeEnrollmentCode.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Create Quiz</h5>
                    <p class="card-text">Create MCQs for your courses.</p>
                    <a href="CreateQuiz.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Create Assignment</h5>
                    <p class="card-text">Assign tasks to students.</p>
                    <a href="CreateAssignment.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Manage Assignments</h5>
                    <p class="card-text">View, edit, and delete assignments.</p>
                    <a href="ManageAssignments.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
    </div>
    <div class="row mt-3">
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Share Resources</h5>
                    <p class="card-text">Upload files for students.</p>
                    <a href="UploadResource.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Manage Resources</h5>
                    <p class="card-text">View, edit, and delete uploaded resources.</p>
                    <a href="ManageResources.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">View Course Students</h5>
                    <p class="card-text">View students enrolled in your courses.</p>
                    <a href="Courses.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Settings</h5>
                    <p class="card-text">Manage your settings.</p>
                    <a href="TeacherSettings.aspx" class="btn btn-primary">Go</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>