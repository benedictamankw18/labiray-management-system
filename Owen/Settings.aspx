<%@ Page Title="Admin Settings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="Owen.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h2><i class="fas fa-cog"></i> Admin Settings</h2>
                <hr />

                <!-- Success/Error Messages -->
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </asp:Panel>

                <!-- Settings Tabs -->
                <ul class="nav nav-tabs" id="settingsTabs" role="tablist">
                    <li class="nav-item">
                        <a class="nav-link active" id="system-tab" data-toggle="tab" href="#system" role="tab">System</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="users-tab" data-toggle="tab" href="#users" role="tab">Users</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="courses-tab" data-toggle="tab" href="#courses" role="tab">Courses</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="security-tab" data-toggle="tab" href="#security" role="tab">Security</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="email-tab" data-toggle="tab" href="#email" role="tab">Email</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="maintenance-tab" data-toggle="tab" href="#maintenance" role="tab">Maintenance</a>
                    </li>
                </ul>

                <div class="tab-content" id="settingsTabContent">
                    <!-- System Settings -->
                    <div class="tab-pane fade show active" id="system" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>System Configuration</h5>
                            </div>
                            <div class="card-body">
                                <div class="form-group">
                                    <label for="txtSystemName">System Name</label>
                                    <asp:TextBox ID="txtSystemName" runat="server" CssClass="form-control" placeholder="Learning Management System"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="txtInstitutionName">Institution Name</label>
                                    <asp:TextBox ID="txtInstitutionName" runat="server" CssClass="form-control" placeholder="Your Institution"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="txtContactEmail">Contact Email</label>
                                    <asp:TextBox ID="txtContactEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="admin@institution.edu"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="txtSupportPhone">Support Phone</label>
                                    <asp:TextBox ID="txtSupportPhone" runat="server" CssClass="form-control" placeholder="+1 (555) 123-4567"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="txtMaxFileSize">Maximum File Upload Size (MB)</label>
                                    <asp:TextBox ID="txtMaxFileSize" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                </div>
                                <asp:Button ID="btnSaveSystem" runat="server" Text="Save System Settings" CssClass="btn btn-primary" OnClick="btnSaveSystem_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- User Settings -->
                    <div class="tab-pane fade" id="users" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>User Management Settings</h5>
                            </div>
                            <div class="card-body">
                                <div class="form-group">
                                    <label for="chkAllowRegistration">Allow Student Self-Registration</label>
                                    <asp:CheckBox ID="chkAllowRegistration" runat="server" CssClass="form-check-input" />
                                </div>
                                <div class="form-group">
                                    <label for="txtDefaultPassword">Default Password for New Users</label>
                                    <asp:TextBox ID="txtDefaultPassword" runat="server" CssClass="form-control" TextMode="Password" Text="password123"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="chkRequireEmailVerification">Require Email Verification</label>
                                    <asp:CheckBox ID="chkRequireEmailVerification" runat="server" CssClass="form-check-input" />
                                </div>
                                <div class="form-group">
                                    <label for="txtSessionTimeout">Session Timeout (minutes)</label>
                                    <asp:TextBox ID="txtSessionTimeout" runat="server" CssClass="form-control" TextMode="Number" Text="60"></asp:TextBox>
                                </div>
                                <asp:Button ID="btnSaveUsers" runat="server" Text="Save User Settings" CssClass="btn btn-primary" OnClick="btnSaveUsers_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Course Settings -->
                    <div class="tab-pane fade" id="courses" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>Course Management Settings</h5>
                            </div>
                            <div class="card-body">
                                <div class="form-group">
                                    <label for="chkAutoGenerateCodes">Auto-Generate Enrollment Codes</label>
                                    <asp:CheckBox ID="chkAutoGenerateCodes" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <div class="form-group">
                                    <label for="txtCodeLength">Enrollment Code Length</label>
                                    <asp:TextBox ID="txtCodeLength" runat="server" CssClass="form-control" TextMode="Number" Text="8"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="chkAllowMultipleEnrollments">Allow Students to Enroll in Multiple Courses</label>
                                    <asp:CheckBox ID="chkAllowMultipleEnrollments" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <div class="form-group">
                                    <label for="txtMaxCoursesPerStudent">Maximum Courses per Student</label>
                                    <asp:TextBox ID="txtMaxCoursesPerStudent" runat="server" CssClass="form-control" TextMode="Number" Text="10"></asp:TextBox>
                                </div>
                                <asp:Button ID="btnSaveCourses" runat="server" Text="Save Course Settings" CssClass="btn btn-primary" OnClick="btnSaveCourses_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Security Settings -->
                    <div class="tab-pane fade" id="security" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>Security Settings</h5>
                            </div>
                            <div class="card-body">
                                <div class="form-group">
                                    <label for="txtMinPasswordLength">Minimum Password Length</label>
                                    <asp:TextBox ID="txtMinPasswordLength" runat="server" CssClass="form-control" TextMode="Number" Text="8"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="chkRequireSpecialChars">Require Special Characters</label>
                                    <asp:CheckBox ID="chkRequireSpecialChars" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <div class="form-group">
                                    <label for="chkRequireNumbers">Require Numbers</label>
                                    <asp:CheckBox ID="chkRequireNumbers" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <div class="form-group">
                                    <label for="txtMaxLoginAttempts">Maximum Login Attempts</label>
                                    <asp:TextBox ID="txtMaxLoginAttempts" runat="server" CssClass="form-control" TextMode="Number" Text="5"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="txtLockoutDuration">Account Lockout Duration (minutes)</label>
                                    <asp:TextBox ID="txtLockoutDuration" runat="server" CssClass="form-control" TextMode="Number" Text="30"></asp:TextBox>
                                </div>
                                <asp:Button ID="btnSaveSecurity" runat="server" Text="Save Security Settings" CssClass="btn btn-primary" OnClick="btnSaveSecurity_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Email Settings -->
                    <div class="tab-pane fade" id="email" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>Email Configuration</h5>
                            </div>
                            <div class="card-body">
                                <div class="form-group">
                                    <label for="txtSMTPServer">SMTP Server</label>
                                    <asp:TextBox ID="txtSMTPServer" runat="server" CssClass="form-control" placeholder="smtp.gmail.com"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="txtSMTPPort">SMTP Port</label>
                                    <asp:TextBox ID="txtSMTPPort" runat="server" CssClass="form-control" TextMode="Number" Text="587"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="txtSMTPUsername">SMTP Username</label>
                                    <asp:TextBox ID="txtSMTPUsername" runat="server" CssClass="form-control" placeholder="your-email@gmail.com"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="txtSMTPPassword">SMTP Password</label>
                                    <asp:TextBox ID="txtSMTPPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="chkEnableSSL">Enable SSL</label>
                                    <asp:CheckBox ID="chkEnableSSL" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <asp:Button ID="btnSaveEmail" runat="server" Text="Save Email Settings" CssClass="btn btn-primary" OnClick="btnSaveEmail_Click" />
                                <asp:Button ID="btnTestEmail" runat="server" Text="Test Email Configuration" CssClass="btn btn-secondary ml-2" OnClick="btnTestEmail_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Maintenance Settings -->
                    <div class="tab-pane fade" id="maintenance" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>System Maintenance</h5>
                            </div>
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-6">
                                        <h6>Database Operations</h6>
                                        <asp:Button ID="btnBackupDatabase" runat="server" Text="Backup Database" CssClass="btn btn-warning btn-block" OnClick="btnBackupDatabase_Click" />
                                        <asp:Button ID="btnClearLogs" runat="server" Text="Clear System Logs" CssClass="btn btn-info btn-block mt-2" OnClick="btnClearLogs_Click" />
                                        <asp:Button ID="btnResetDemoData" runat="server" Text="Reset Demo Data" CssClass="btn btn-danger btn-block mt-2" OnClick="btnResetDemoData_Click"
                                                    OnClientClick="return confirm('This will reset all demo data. Are you sure?');" />
                                    </div>
                                    <div class="col-md-6">
                                        <h6>System Information</h6>
                                        <div class="form-group">
                                            <label>Database Status:</label>
                                            <asp:Label ID="lblDbStatus" runat="server" CssClass="form-control-plaintext" Text="Connected"></asp:Label>
                                        </div>
                                        <div class="form-group">
                                            <label>Total Users:</label>
                                            <asp:Label ID="lblTotalUsers" runat="server" CssClass="form-control-plaintext"></asp:Label>
                                        </div>
                                        <div class="form-group">
                                            <label>Total Courses:</label>
                                            <asp:Label ID="lblTotalCourses" runat="server" CssClass="form-control-plaintext"></asp:Label>
                                        </div>
                                        <div class="form-group">
                                            <label>System Version:</label>
                                            <asp:Label ID="lblVersion" runat="server" CssClass="form-control-plaintext" Text="1.0.0"></asp:Label>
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