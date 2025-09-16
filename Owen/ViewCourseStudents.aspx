<%@ Page Title="Course Students" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewCourseStudents.aspx.cs" Inherits="Owen.ViewCourseStudents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h2><i class="fas fa-users"></i> Course Students</h2>
                <p class="text-muted">View students enrolled in this course</p>
                <hr />

                <!-- Success/Error Messages -->
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </asp:Panel>
            </div>
        </div>

        <!-- Course Information -->
        <div class="row mb-4">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0">
                            <i class="fas fa-info-circle me-2"></i>
                            <asp:Label ID="lblCourseName" runat="server" Text="Course Information"></asp:Label>
                        </h5>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-6">
                                <p><strong>Course:</strong> <asp:Label ID="lblCourseTitle" runat="server"></asp:Label></p>
                                <p><strong>Teacher:</strong> <asp:Label ID="lblTeacherName" runat="server"></asp:Label></p>
                            </div>
                            <div class="col-md-6">
                                <p><strong>Total Students:</strong> <asp:Label ID="lblTotalStudents" runat="server"></asp:Label></p>
                                <p><strong>Enrollment Code:</strong> <asp:Label ID="lblEnrollmentCode" runat="server"></asp:Label></p>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <p><strong>Description:</strong></p>
                                <p><asp:Label ID="lblCourseDescription" runat="server"></asp:Label></p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Students Grid -->
        <div class="row">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0">
                            <i class="fas fa-users me-2"></i>
                            Enrolled Students
                        </h5>
                    </div>
                    <div class="card-body">
                        <asp:UpdatePanel ID="upStudents" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:GridView ID="gvStudents" runat="server" CssClass="table table-striped table-hover" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Student Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStudentName" runat="server" Text='<%# Eval("StudentName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Username">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUsername" runat="server" Text='<%# Eval("Username") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Email">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEmail" runat="server" Text='<%# Eval("Email") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Enrollment Date">
                                            <ItemTemplate>
                                                <asp:Label ID="lblEnrollmentDate" runat="server" Text='<%# Eval("DateEnrolled", "{0:MMM dd, yyyy}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <!-- Empty Data Template -->
                        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center py-4">
                            <i class="fas fa-users fa-3x text-muted mb-3"></i>
                            <h5 class="text-muted">No students enrolled</h5>
                            <p class="text-muted">No students have enrolled in this course yet.</p>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>

        <!-- Back Button -->
        <div class="row mt-4">
            <div class="col-md-12">
                <asp:Button ID="btnBack" runat="server" Text="Back to Dashboard" CssClass="btn btn-secondary" OnClick="btnBack_Click" />
            </div>
        </div>
    </div>
</asp:Content>