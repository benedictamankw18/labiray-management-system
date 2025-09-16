<%@ Page Title="Manage Assignments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ManageAssignments.aspx.cs" Inherits="Owen.ManageAssignments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Manage Assignments</h2>
    <div class="row">
        <div class="col-md-12">
            <div class="card">
                <div class="card-header">
                    <h5 class="mb-0">All Assignments</h5>
                </div>
                <div class="card-body">
                    <asp:UpdatePanel ID="upAssignments" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <!-- Success/Error Messages -->
                            <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </asp:Panel>

                            <asp:GridView ID="gvAssignments" runat="server" CssClass="table table-striped table-hover" AutoGenerateColumns="false"
                                DataKeyNames="AssignmentId" OnRowCommand="gvAssignments_RowCommand" OnRowEditing="gvAssignments_RowEditing"
                                OnRowCancelingEdit="gvAssignments_RowCancelingEdit" OnRowUpdating="gvAssignments_RowUpdating"
                                OnRowDeleting="gvAssignments_RowDeleting">
                                <Columns>
                                    <asp:TemplateField HeaderText="Assignment Title">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTitle" runat="server" Text='<%# Eval("Title") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtTitle" runat="server" Text='<%# Eval("Title") %>' CssClass="form-control" MaxLength="200"></asp:TextBox>
                                        </EditItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Description">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtDescription" runat="server" Text='<%# Eval("Description") %>' TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                                        </EditItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Course">
                                        <ItemTemplate>
                                            <asp:Label ID="lblCourseName" runat="server" Text='<%# Eval("Course.Name") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:DropDownList ID="ddlCourses" runat="server" CssClass="form-control" DataTextField="Name" DataValueField="CourseId"></asp:DropDownList>
                                        </EditItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Due Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDueDate" runat="server" Text='<%# Eval("DueDate", "{0:yyyy-MM-dd}") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtDueDate" runat="server" Text='<%# Eval("DueDate", "{0:yyyy-MM-dd}") %>' TextMode="Date" CssClass="form-control"></asp:TextBox>
                                        </EditItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="File">
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkFile" runat="server" Text='<%# Eval("FilePath") != null ? "View File" : "No File" %>'
                                                NavigateUrl='<%# Eval("FilePath") %>' Target="_blank" Visible='<%# Eval("FilePath") != null %>'></asp:HyperLink>
                                            <asp:Label ID="lblNoFile" runat="server" Text="No File" Visible='<%# Eval("FilePath") == null %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Actions">
                                        <ItemTemplate>
                                            <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="Edit" CssClass="btn btn-warning btn-sm" />
                                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="Delete" CssClass="btn btn-danger btn-sm ml-1"
                                                OnClientClick="return confirm('Are you sure you want to delete this assignment?');" />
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
                                <i class="fas fa-clipboard-list fa-3x text-muted mb-3"></i>
                                <h5 class="text-muted">No assignments found</h5>
                                <p class="text-muted">You haven't created any assignments yet.</p>
                                <a href="CreateAssignment.aspx" class="btn btn-primary">Create Your First Assignment</a>
                            </asp:Panel>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="gvAssignments" EventName="RowCommand" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>