<%@ Page Title="Change Enrollment Code" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ChangeEnrollmentCode.aspx.cs" Inherits="Owen.ChangeEnrollmentCode" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Change Enrollment Code</h2>
    <asp:GridView ID="gvCourses" runat="server" AutoGenerateColumns="false" CssClass="table table-striped" OnRowCommand="gvCourses_RowCommand">
        <Columns>
            <asp:BoundField DataField="Name" HeaderText="Course Name" />
            <asp:BoundField DataField="EnrollmentCode" HeaderText="Current Code" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="btnChange" runat="server" Text="Change Code" CommandName="ChangeCode" CommandArgument='<%# Eval("CourseId") %>' CssClass="btn btn-primary" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>
</asp:Content>