<%@ Page Title="Teacher Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TeacherReports.aspx.cs" Inherits="Owen.TeacherReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Course Reports</h2>
    <asp:DropDownList ID="ddlCourses" runat="server" CssClass="form-control mb-3" AutoPostBack="true" OnSelectedIndexChanged="ddlCourses_SelectedIndexChanged"></asp:DropDownList>
    <div id="reportContainer" runat="server" visible="false">
        <h3>Enrolled Students</h3>
        <asp:GridView ID="gvStudents" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField DataField="Username" HeaderText="Student" />
                <asp:BoundField DataField="Email" HeaderText="Email" />
            </Columns>
        </asp:GridView>
        <h3>Quiz Attempts</h3>
        <asp:GridView ID="gvQuizAttempts" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField DataField="StudentName" HeaderText="Student" />
                <asp:BoundField DataField="QuizTitle" HeaderText="Quiz" />
                <asp:BoundField DataField="Score" HeaderText="Score" />
                <asp:BoundField DataField="DateAttempted" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
            </Columns>
        </asp:GridView>
        <h3>Assignment Submissions</h3>
        <asp:GridView ID="gvSubmissions" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField DataField="StudentName" HeaderText="Student" />
                <asp:BoundField DataField="AssignmentTitle" HeaderText="Assignment" />
                <asp:BoundField DataField="Score" HeaderText="Score" />
                <asp:BoundField DataField="DateSubmitted" HeaderText="Submitted" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:HyperLink ID="hlDownload" runat="server" Text="Download" NavigateUrl='<%# Eval("FilePath") %>' Target="_blank"></asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>