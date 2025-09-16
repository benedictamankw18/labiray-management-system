<%@ Page Title="Submit Assignment" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SubmitAssignment.aspx.cs" Inherits="Owen.SubmitAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Submit Assignment</h2>
    <asp:DropDownList ID="ddlAssignments" runat="server" CssClass="form-control mb-3" AutoPostBack="true" OnSelectedIndexChanged="ddlAssignments_SelectedIndexChanged"></asp:DropDownList>
    <div id="assignmentDetails" runat="server" visible="false">
        <h4><asp:Label ID="lblTitle" runat="server"></asp:Label></h4>
        <p><asp:Label ID="lblDescription" runat="server"></asp:Label></p>
        <p>Due Date: <asp:Label ID="lblDueDate" runat="server"></asp:Label></p>

        <!-- Teacher uploaded files section -->
        <div id="teacherFiles" runat="server" visible="false" class="mb-3">
            <h5>Assignment Files:</h5>
            <asp:Repeater ID="rptTeacherFiles" runat="server">
                <ItemTemplate>
                    <div class="d-flex align-items-center mb-2">
                        <i class="fas fa-file me-2"></i>
                        <asp:LinkButton ID="lnkDownload" runat="server" Text='<%# Eval("FileName") %>'
                            CommandArgument='<%# Eval("FilePath") %>' OnClick="lnkDownload_Click"
                            CssClass="text-decoration-none"></asp:LinkButton>
                        <span class="text-muted ms-2">(<asp:Label ID="lblFileSize" runat="server" Text='<%# Eval("FileSize") %>'></asp:Label>)</span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <div class="form-group">
            <label for="fuFile">Select File to Submit:</label>
            <asp:FileUpload ID="fuFile" runat="server" CssClass="form-control" />
        </div>
        <asp:Button ID="btnSubmit" runat="server" Text="Submit Assignment" OnClick="btnSubmit_Click" CssClass="btn btn-primary" Enabled="false" />

        <!-- Submission status section -->
        <div id="submissionStatus" runat="server" visible="false" class="mt-3">
            <div class="alert alert-info">
                <h5><i class="fas fa-check-circle me-2"></i>Assignment Already Submitted</h5>
                <p class="mb-1">You submitted this assignment on: <strong><asp:Label ID="lblSubmissionDate" runat="server"></asp:Label></strong></p>
                <p class="mb-0">File: <asp:Label ID="lblSubmittedFile" runat="server"></asp:Label></p>
            </div>
        </div>

        <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>
    </div>
</asp:Content>