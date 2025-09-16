<%@ Page Title="Student Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StudentReports.aspx.cs" Inherits="Owen.StudentReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Your Progress Report</h2>
    <h3>Enrolled Courses</h3>
    <asp:GridView ID="gvCourses" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Name" HeaderText="Course" />
            <asp:BoundField DataField="Description" HeaderText="Description" />
            <asp:BoundField DataField="DateEnrolled" HeaderText="Enrolled" DataFormatString="{0:yyyy-MM-dd}" />
        </Columns>
    </asp:GridView>
    <h3>Quiz Performance</h3>
    <asp:GridView ID="gvQuizStats" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="CourseName" HeaderText="Course" />
            <asp:BoundField DataField="QuizzesTaken" HeaderText="Quizzes Taken" />
            <asp:BoundField DataField="AverageScore" HeaderText="Average Score" DataFormatString="{0:F2}" />
        </Columns>
    </asp:GridView>
    <h3>Assignment Status</h3>
    <asp:GridView ID="gvAssignmentStats" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="CourseName" HeaderText="Course" />
            <asp:BoundField DataField="AssignmentsSubmitted" HeaderText="Submitted" />
            <asp:BoundField DataField="AssignmentsGraded" HeaderText="Graded" />
        </Columns>
    </asp:GridView>
</asp:Content>