<%@ Page Title="Upload Resource" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UploadResource.aspx.cs" Inherits="Owen.UploadResource" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Upload Resource</h2>
    <div class="form-group">
        <label for="ddlCourses">Course:</label>
        <asp:DropDownList ID="ddlCourses" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
    <div class="form-group">
        <label for="txtTitle">Resource Title:</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <div class="form-group">
        <label for="fuFile">Select File:</label>
        <asp:FileUpload ID="fuFile" runat="server" CssClass="form-control" />
    </div>
    <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" CssClass="btn btn-primary" />
    <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>
</asp:Content>