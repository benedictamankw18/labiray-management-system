<%@ Page Title="Course Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreateCourse.aspx.cs" Inherits="Owen.CreateCourse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h2><i class="fas fa-book"></i> Course Management</h2>
                <hr />

                <!-- Success/Error Messages -->
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </asp:Panel>
            </div>
        </div>

        <!-- Course Management Table -->
        <div class="row">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 class="mb-0">All Courses</h5>
                        <asp:Button ID="btnAddNewCourse" runat="server" Text="Add New Course" CssClass="btn btn-success btn-sm" OnClick="btnAddNewCourse_Click" />
                    </div>
                    <div class="card-body">
                        <asp:GridView ID="gvCourses" runat="server" CssClass="table table-striped table-hover" AutoGenerateColumns="false"
                            DataKeyNames="CourseId" OnRowEditing="gvCourses_RowEditing" OnRowCancelingEdit="gvCourses_RowCancelingEdit"
                            OnRowUpdating="gvCourses_RowUpdating" OnRowDeleting="gvCourses_RowDeleting" OnRowCommand="gvCourses_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Course Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCourseName" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtCourseName" runat="server" Text='<%# Eval("Name") %>' CssClass="form-control form-control-sm"></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtDescription" runat="server" Text='<%# Eval("Description") %>' TextMode="MultiLine" Rows="2" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Enrollment Code">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEnrollmentCode" runat="server" Text='<%# Eval("EnrollmentCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtEnrollmentCode" runat="server" Text='<%# Eval("EnrollmentCode") %>' CssClass="form-control form-control-sm"></asp:TextBox>
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Teacher">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTeacherName" runat="server" Text='<%# Eval("TeacherName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="ddlTeacher" runat="server" CssClass="form-control form-control-sm">
                                        </asp:DropDownList>
                                    </EditItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Students Enrolled">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStudentCount" runat="server" Text='<%# Eval("StudentCount") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Actions">
                                    <ItemTemplate>
                                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="Edit" CssClass="btn btn-warning btn-sm" />
                                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="Delete" CssClass="btn btn-danger btn-sm ml-1"
                                                    OnClientClick="return confirm('Are you sure you want to delete this course? This will also remove all enrollments.');" />
                                        <asp:Button ID="btnViewStudents" runat="server" Text="Students" CommandName="ViewStudents" CommandArgument='<%# Eval("CourseId") %>' CssClass="btn btn-info btn-sm ml-1" />
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CommandName="Update" CssClass="btn btn-success btn-sm" />
                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CommandName="Cancel" CssClass="btn btn-secondary btn-sm ml-1" />
                                    </EditItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <!-- Empty Data Template -->
                        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center py-4">
                            <i class="fas fa-book fa-3x text-muted mb-3"></i>
                            <h5 class="text-muted">No courses found</h5>
                            <p class="text-muted">Click "Add New Course" to create your first course.</p>
                        </asp:Panel>
                </div>
            </div>
        </div>
    </div>

        <!-- Add New Course Form -->
        <asp:Panel ID="pnlAddForm" runat="server" Visible="false" CssClass="mt-3">
            <div class="card">
                <div class="card-header">
                    <h5>Add New Course</h5>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Course Name:</label>
                                <asp:TextBox ID="txtNewCourseName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-group">
                                <label>Description:</label>
                                <asp:TextBox ID="txtNewDescription" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <div class="form-group">
                                <label>Assign Teacher:</label>
                                <asp:DropDownList ID="ddlNewTeacher" runat="server" CssClass="form-control"></asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-2">
                            <div class="form-group">
                                <label>&nbsp;</label><br />
                                <asp:Button ID="btnSaveNewCourse" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveNewCourse_Click" />
                                <asp:Button ID="btnCancelNewCourse" runat="server" Text="Cancel" CssClass="btn btn-secondary ml-1" OnClick="btnCancelNewCourse_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>

        <!-- Legacy Form (for backward compatibility) -->
        <div class="row mt-3" style="display: none;">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-header">
                        <h5>Create Course (Legacy)</h5>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label>Course Name:</label>
                                    <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label>Description:</label>
                                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>Assign Teacher:</label>
                                    <asp:DropDownList ID="ddlTeachers" runat="server" CssClass="form-control"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label>&nbsp;</label><br />
                                    <asp:Button ID="btnCreateCourse" runat="server" Text="Create Course" CssClass="btn btn-primary" OnClick="btnCreateCourse_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div></asp:Content>
