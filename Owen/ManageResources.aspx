<%@ Page Title="Manage Resources" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ManageResources.aspx.cs" Inherits="Owen.ManageResources" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h2><i class="fas fa-folder-open"></i> Manage Resources</h2>
                <hr />

                <!-- Success/Error Messages -->
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </asp:Panel>

                <!-- Resources Grid -->
                <div class="card">
                    <div class="card-header">
                        <h5>Your Uploaded Resources</h5>
                    </div>
                    <div class="card-body">
                        <asp:UpdatePanel ID="upResources" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvResources" runat="server" CssClass="table table-striped table-hover"
                                    AutoGenerateColumns="false" DataKeyNames="ResourceId"
                                    OnRowEditing="gvResources_RowEditing"
                                    OnRowCancelingEdit="gvResources_RowCancelingEdit"
                                    OnRowUpdating="gvResources_RowUpdating"
                                    OnRowDeleting="gvResources_RowDeleting"
                                    OnRowCommand="gvResources_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="ResourceId" HeaderText="ID" ReadOnly="true" />

                                        <asp:TemplateField HeaderText="Title">
                                            <ItemTemplate>
                                                <%# Eval("Title") %>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtTitle" runat="server" Text='<%# Bind("Title") %>' CssClass="form-control" />
                                            </EditItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Course">
                                            <ItemTemplate>
                                                <%# Eval("Course.Name") %>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-control"
                                                    DataTextField="Name" DataValueField="CourseId">
                                                </asp:DropDownList>
                                            </EditItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="ResourceType" HeaderText="Type" ReadOnly="true" />

                                        <asp:TemplateField HeaderText="File">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hlDownload" runat="server"
                                                    Text='<%# System.IO.Path.GetFileName(Eval("FilePath").ToString()) %>'
                                                    NavigateUrl='<%# Eval("FilePath") %>' Target="_blank"
                                                    CssClass="btn btn-sm btn-outline-primary">
                                                    <i class="fas fa-download"></i> Download
                                                </asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit"
                                                    CssClass="btn btn-sm btn-outline-warning" ToolTip="Edit">
                                                    <i class="fas fa-edit"></i> Edit
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete"
                                                    CssClass="btn btn-sm btn-outline-danger ml-1"
                                                    OnClientClick="return confirm('Are you sure you want to delete this resource?');"
                                                    ToolTip="Delete">
                                                    <i class="fas fa-trash"></i> Delete
                                                </asp:LinkButton>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update"
                                                    CssClass="btn btn-sm btn-success" ToolTip="Update">
                                                    <i class="fas fa-save"></i> Update
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnCancel" runat="server" CommandName="Cancel"
                                                    CssClass="btn btn-sm btn-secondary ml-1" ToolTip="Cancel">
                                                    <i class="fas fa-times"></i> Cancel
                                                </asp:LinkButton>
                                            </EditItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="alert alert-info">
                                            <i class="fas fa-info-circle"></i> No resources found. <a href="UploadResource.aspx">Upload your first resource</a>.
                                        </div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <!-- Resource Statistics -->
                <div class="row mt-4">
                    <div class="col-md-3">
                        <div class="card text-center">
                            <div class="card-body">
                                <h5 class="card-title">
                                    <asp:Label ID="lblTotalResources" runat="server" Text="0"></asp:Label>
                                </h5>
                                <p class="card-text">Total Resources</p>
                                <i class="fas fa-folder fa-2x text-primary"></i>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="card text-center">
                            <div class="card-body">
                                <h5 class="card-title">
                                    <asp:Label ID="lblTotalSize" runat="server" Text="0 MB"></asp:Label>
                                </h5>
                                <p class="card-text">Total Size</p>
                                <i class="fas fa-hdd fa-2x text-success"></i>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="card text-center">
                            <div class="card-body">
                                <h5 class="card-title">
                                    <asp:Label ID="lblPDFCount" runat="server" Text="0"></asp:Label>
                                </h5>
                                <p class="card-text">PDF Files</p>
                                <i class="fas fa-file-pdf fa-2x text-danger"></i>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="card text-center">
                            <div class="card-body">
                                <h5 class="card-title">
                                    <asp:Label ID="lblOtherCount" runat="server" Text="0"></asp:Label>
                                </h5>
                                <p class="card-text">Other Files</p>
                                <i class="fas fa-file fa-2x text-warning"></i>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Bootstrap and jQuery -->
    <script src="https://code.jquery.com/jquery-3.5.1.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.5.2/dist/js/bootstrap.bundle.min.js"></script>
</asp:Content>