<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="Owen.Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h2><i class="fas fa-chart-bar"></i> System Reports</h2>
                <hr />

                <!-- Report Type Selection -->
                <div class="card mb-4">
                    <div class="card-header">
                        <h5>Report Types</h5>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-6">
                                <asp:Button ID="btnGenerateUserReport" runat="server" Text="Generate User Report" OnClick="btnGenerateUserReport_Click" CssClass="btn btn-primary btn-block" />
                            </div>
                            <div class="col-md-6">
                                <asp:Button ID="btnGenerateCourseReport" runat="server" Text="Generate Course Report" OnClick="btnGenerateCourseReport_Click" CssClass="btn btn-success btn-block" />
                            </div>
                        </div>
                        <div class="row mt-3">
                            <div class="col-md-6">
                                <asp:Button ID="btnGenerateEnrollmentReport" runat="server" Text="Generate Enrollment Report" OnClick="btnGenerateEnrollmentReport_Click" CssClass="btn btn-info btn-block" />
                            </div>
                            <div class="col-md-6">
                                <asp:Button ID="btnGenerateActivityReport" runat="server" Text="Generate Activity Report" OnClick="btnGenerateActivityReport_Click" CssClass="btn btn-warning btn-block" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Report Display Area -->
                <div class="card">
                    <div class="card-header d-flex justify-content-between align-items-center">
                        <h5 id="reportTitle" runat="server">Select a report type to generate</h5>
                        <asp:Button ID="btnExportPDF" runat="server" Text="Export to PDF" OnClick="btnExportPDF_Click" CssClass="btn btn-secondary" Visible="false" />
                    </div>
                    <div class="card-body">
                        <!-- Message Panel -->
                        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                        </asp:Panel>

                        <asp:GridView ID="gvReport" runat="server" CssClass="table table-striped table-hover" AutoGenerateColumns="false" Visible="false">
                        </asp:GridView>

                        <!-- Summary Statistics -->
                        <div id="divSummary" runat="server" class="mt-3" visible="false">
                            <div class="row">
                                <div class="col-md-3">
                                    <div class="card bg-primary text-white">
                                        <div class="card-body text-center">
                                            <asp:Label ID="lblTotalUsers" runat="server" CssClass="h4 mb-0">0</asp:Label>
                                            <p class="mb-0">Total Users</p>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="card bg-success text-white">
                                        <div class="card-body text-center">
                                            <asp:Label ID="lblTotalCourses" runat="server" CssClass="h4 mb-0">0</asp:Label>
                                            <p class="mb-0">Total Courses</p>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="card bg-info text-white">
                                        <div class="card-body text-center">
                                            <asp:Label ID="lblTotalEnrollments" runat="server" CssClass="h4 mb-0">0</asp:Label>
                                            <p class="mb-0">Total Enrollments</p>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-3">
                                    <div class="card bg-warning text-white">
                                        <div class="card-body text-center">
                                            <asp:Label ID="lblActiveCourses" runat="server" CssClass="h4 mb-0">0</asp:Label>
                                            <p class="mb-0">Active Courses</p>
                                        </div>
                                    </div>
                                </div>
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