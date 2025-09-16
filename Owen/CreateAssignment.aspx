<%@ Page Title="Create Assignment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreateAssignment.aspx.cs" Inherits="Owen.CreateAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Create Assignment</h2>
    <div class="form-group">
        <label for="ddlCourses">Course:</label>
        <asp:DropDownList ID="ddlCourses" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
    <div class="form-group">
        <label for="txtTitle">Assignment Title:</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="form-group">
        <label for="txtDescription">Question:</label>
        <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
    </div>
     <div class="form-group">
        <label for="fuAssignmentFile">Assignment File (PDF - Optional):</label>
        <asp:FileUpload ID="fuAssignmentFile" runat="server" CssClass="form-control" accept=".pdf" />
        <small class="form-text text-muted">Upload a PDF file for this assignment (optional)</small>
    </div>
    <div class="form-group">
        <label for="txtDueDate">Due Date:</label>
        <asp:TextBox ID="txtDueDate" runat="server" TextMode="Date" CssClass="form-control" MaxLength="10"></asp:TextBox>
        <small class="form-text text-muted">Due date must be today or in the future</small>
    </div>
   
    <asp:Button ID="btnCreateAssignment" runat="server" Text="Create Assignment" OnClick="btnCreateAssignment_Click" CssClass="btn btn-primary" />
    <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>
</asp:Content>