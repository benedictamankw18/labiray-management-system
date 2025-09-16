<%@ Page Title="Enroll in Course" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="EnrollCourse.aspx.cs" Inherits="Owen.EnrollCourse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Enroll in Course</h2>
    <div class="form-group">
        <label for="txtEnrollmentCode">Enrollment Code:</label>
        <asp:TextBox ID="txtEnrollmentCode" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <asp:Button ID="btnEnroll" runat="server" Text="Enroll" OnClick="btnEnroll_Click" CssClass="btn btn-primary" />
    <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>
    <br /><br />
    <h3>Your Enrolled Courses</h3>
    <asp:GridView ID="gvEnrolledCourses" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Name" HeaderText="Course Name" />
            <asp:BoundField DataField="Description" HeaderText="Description" />
        </Columns>
    </asp:GridView>
</asp:Content>