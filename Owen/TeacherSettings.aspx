<%@ Page Title="Teacher Settings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TeacherSettings.aspx.cs" Inherits="Owen.TeacherSettings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h2><i class="fas fa-user-cog"></i> Teacher Settings</h2>
                <hr />

                <!-- Success/Error Messages -->
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </asp:Panel>

                <!-- Settings Tabs -->
                <ul class="nav nav-tabs" id="teacherSettingsTabs" role="tablist">
                    <li class="nav-item">
                        <a class="nav-link active" id="profile-tab" data-toggle="tab" href="#profile" role="tab">Profile</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="preferences-tab" data-toggle="tab" href="#preferences" role="tab">Preferences</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="notifications-tab" data-toggle="tab" href="#notifications" role="tab">Notifications</a>
                    </li>
                    <li class="nav-item">
                        <a class="nav-link" id="grading-tab" data-toggle="tab" href="#grading" role="tab">Grading</a>
                    </li>
                </ul>

                <div class="tab-content" id="teacherSettingsTabContent">
                    <!-- Profile Settings -->
                    <div class="tab-pane fade show active" id="profile" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>Profile Information</h5>
                            </div>
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtFirstName">First Name</label>
                                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" placeholder="Enter first name"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <label for="txtLastName">Last Name</label>
                                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" placeholder="Enter last name"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <label for="txtEmail">Email Address</label>
                                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="teacher@institution.edu"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <label for="txtPhone">Phone Number</label>
                                            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="+1 (555) 123-4567"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtDepartment">Department</label>
                                            <asp:TextBox ID="txtDepartment" runat="server" CssClass="form-control" placeholder="e.g., Computer Science"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <label for="txtOffice">Office Location</label>
                                            <asp:TextBox ID="txtOffice" runat="server" CssClass="form-control" placeholder="e.g., Building A, Room 101"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <label for="txtOfficeHours">Office Hours</label>
                                            <asp:TextBox ID="txtOfficeHours" runat="server" CssClass="form-control" placeholder="e.g., Mon-Fri 9AM-5PM"></asp:TextBox>
                                        </div>
                                        <div class="form-group">
                                            <label for="txtBio">Biography</label>
                                            <asp:TextBox ID="txtBio" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Brief biography for students"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <asp:Button ID="btnSaveProfile" runat="server" Text="Save Profile" CssClass="btn btn-primary" OnClick="btnSaveProfile_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Preferences Settings -->
                    <div class="tab-pane fade" id="preferences" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>Teaching Preferences</h5>
                            </div>
                            <div class="card-body">
                                <div class="form-group">
                                    <label for="ddlDefaultView">Default Dashboard View</label>
                                    <asp:DropDownList ID="ddlDefaultView" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Courses Overview" Value="courses"></asp:ListItem>
                                        <asp:ListItem Text="Assignments" Value="assignments"></asp:ListItem>
                                        <asp:ListItem Text="Students" Value="students"></asp:ListItem>
                                        <asp:ListItem Text="Reports" Value="reports"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group">
                                    <label for="ddlItemsPerPage">Items Per Page</label>
                                    <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                        <asp:ListItem Text="25" Value="25"></asp:ListItem>
                                        <asp:ListItem Text="50" Value="50"></asp:ListItem>
                                        <asp:ListItem Text="100" Value="100"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group">
                                    <label for="ddlDateFormat">Date Format</label>
                                    <asp:DropDownList ID="ddlDateFormat" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="MM/DD/YYYY" Value="MM/dd/yyyy"></asp:ListItem>
                                        <asp:ListItem Text="DD/MM/YYYY" Value="dd/MM/yyyy"></asp:ListItem>
                                        <asp:ListItem Text="YYYY-MM-DD" Value="yyyy-MM-dd"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group">
                                    <label for="ddlTimeFormat">Time Format</label>
                                    <asp:DropDownList ID="ddlTimeFormat" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="12 Hour" Value="12"></asp:ListItem>
                                        <asp:ListItem Text="24 Hour" Value="24"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group">
                                    <label for="chkShowCompleted">Show Completed Assignments</label>
                                    <asp:CheckBox ID="chkShowCompleted" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <div class="form-group">
                                    <label for="chkAutoSave">Auto-save Drafts</label>
                                    <asp:CheckBox ID="chkAutoSave" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <asp:Button ID="btnSavePreferences" runat="server" Text="Save Preferences" CssClass="btn btn-primary" OnClick="btnSavePreferences_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Notification Settings -->
                    <div class="tab-pane fade" id="notifications" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>Notification Preferences</h5>
                            </div>
                            <div class="card-body">
                                <h6>Email Notifications</h6>
                                <div class="form-check">
                                    <asp:CheckBox ID="chkEmailNewSubmissions" runat="server" CssClass="form-check-input" Checked="true" />
                                    <label class="form-check-label" for="chkEmailNewSubmissions">New assignment submissions</label>
                                </div>
                                <div class="form-check">
                                    <asp:CheckBox ID="chkEmailLateSubmissions" runat="server" CssClass="form-check-input" Checked="true" />
                                    <label class="form-check-label" for="chkEmailLateSubmissions">Late submissions</label>
                                </div>
                                <div class="form-check">
                                    <asp:CheckBox ID="chkEmailGradeRequests" runat="server" CssClass="form-check-input" Checked="true" />
                                    <label class="form-check-label" for="chkEmailGradeRequests">Grade review requests</label>
                                </div>
                                <div class="form-check">
                                    <asp:CheckBox ID="chkEmailCourseUpdates" runat="server" CssClass="form-check-input" />
                                    <label class="form-check-label" for="chkEmailCourseUpdates">Course updates and announcements</label>
                                </div>

                                <hr />
                                <h6>System Notifications</h6>
                                <div class="form-check">
                                    <asp:CheckBox ID="chkNotifyDueDates" runat="server" CssClass="form-check-input" Checked="true" />
                                    <label class="form-check-label" for="chkNotifyDueDates">Assignment due date reminders</label>
                                </div>
                                <div class="form-check">
                                    <asp:CheckBox ID="chkNotifySystemUpdates" runat="server" CssClass="form-check-input" />
                                    <label class="form-check-label" for="chkNotifySystemUpdates">System updates and maintenance</label>
                                </div>

                                <hr />
                                <h6>Frequency</h6>
                                <div class="form-group">
                                    <label for="ddlEmailFrequency">Email Digest Frequency</label>
                                    <asp:DropDownList ID="ddlEmailFrequency" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Immediately" Value="immediate"></asp:ListItem>
                                        <asp:ListItem Text="Daily" Value="daily"></asp:ListItem>
                                        <asp:ListItem Text="Weekly" Value="weekly"></asp:ListItem>
                                        <asp:ListItem Text="Never" Value="never"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <asp:Button ID="btnSaveNotifications" runat="server" Text="Save Notification Settings" CssClass="btn btn-primary" OnClick="btnSaveNotifications_Click" />
                            </div>
                        </div>
                    </div>

                    <!-- Grading Settings -->
                    <div class="tab-pane fade" id="grading" role="tabpanel">
                        <div class="card mt-3">
                            <div class="card-header">
                                <h5>Grading Preferences</h5>
                            </div>
                            <div class="card-body">
                                <div class="form-group">
                                    <label for="ddlDefaultGradingScale">Default Grading Scale</label>
                                    <asp:DropDownList ID="ddlDefaultGradingScale" runat="server" CssClass="form-control">
                                        <asp:ListItem Text="Percentage (0-100%)" Value="percentage"></asp:ListItem>
                                        <asp:ListItem Text="Letter Grades (A-F)" Value="letter"></asp:ListItem>
                                        <asp:ListItem Text="Points" Value="points"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="form-group">
                                    <label for="txtLatePenalty">Late Submission Penalty (% per day)</label>
                                    <asp:TextBox ID="txtLatePenalty" runat="server" CssClass="form-control" TextMode="Number" Text="10" min="0" max="100"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="chkAllowResubmissions">Allow Resubmissions</label>
                                    <asp:CheckBox ID="chkAllowResubmissions" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <div class="form-group">
                                    <label for="txtMaxResubmissions">Maximum Resubmissions</label>
                                    <asp:TextBox ID="txtMaxResubmissions" runat="server" CssClass="form-control" TextMode="Number" Text="3" min="0"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <label for="chkShowRubrics">Show Grading Rubrics to Students</label>
                                    <asp:CheckBox ID="chkShowRubrics" runat="server" CssClass="form-check-input" Checked="true" />
                                </div>
                                <div class="form-group">
                                    <label for="chkAnonymousGrading">Anonymous Grading</label>
                                    <asp:CheckBox ID="chkAnonymousGrading" runat="server" CssClass="form-check-input" />
                                </div>
                                <div class="form-group">
                                    <label for="txtFeedbackTemplate">Default Feedback Template</label>
                                    <asp:TextBox ID="txtFeedbackTemplate" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"
                                                Text="Thank you for your submission. Your work demonstrates [strengths]. For improvement, please consider [areas for growth]. Overall grade: [grade]"></asp:TextBox>
                                </div>
                                <asp:Button ID="btnSaveGrading" runat="server" Text="Save Grading Settings" CssClass="btn btn-primary" OnClick="btnSaveGrading_Click" />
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