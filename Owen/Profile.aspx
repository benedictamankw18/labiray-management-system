<%@ Page Title="My Profile" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="Owen.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h2><i class="fas fa-user-edit"></i> My Profile</h2>
                <p class="text-muted">Update your account information</p>
                <hr />

                <!-- Success/Error Messages -->
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </asp:Panel>
            </div>
        </div>

        <div class="row">
            <div class="col-md-8">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0"><i class="fas fa-user me-2"></i>Profile Information</h5>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtUsername">Username:</label>
                                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Enter username"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
                                        ErrorMessage="Username is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtEmail">Email:</label>
                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="Enter email"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                        ErrorMessage="Email is required" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                                        ErrorMessage="Please enter a valid email address" CssClass="text-danger" Display="Dynamic"
                                        ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCurrentPassword">Current Password:</label>
                                    <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password"
                                        placeholder="Enter current password to change password"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNewPassword">New Password:</label>
                                    <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password"
                                        placeholder="Enter new password (leave blank to keep current)"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revPassword" runat="server" ControlToValidate="txtNewPassword"
                                        ErrorMessage="Password must be at least 6 characters" CssClass="text-danger" Display="Dynamic"
                                        ValidationExpression="^.{6,}$" Enabled="false"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtConfirmPassword">Confirm New Password:</label>
                                    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password"
                                        placeholder="Confirm new password"></asp:TextBox>
                                    <asp:CompareValidator ID="cvPassword" runat="server" ControlToValidate="txtConfirmPassword"
                                        ControlToCompare="txtNewPassword" ErrorMessage="Passwords do not match" CssClass="text-danger"
                                        Display="Dynamic" Enabled="false"></asp:CompareValidator>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblRole">Role:</label>
                                    <asp:Label ID="lblRole" runat="server" CssClass="form-control-plaintext" style="padding-top: 6px;"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="form-group">
                            <asp:Button ID="btnUpdateProfile" runat="server" Text="Update Profile" CssClass="btn btn-primary"
                                OnClick="btnUpdateProfile_Click" />
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary ml-2"
                                OnClick="btnCancel_Click" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-4">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0"><i class="fas fa-info-circle me-2"></i>Account Information</h5>
                    </div>
                    <div class="card-body">
                        <div class="mb-3">
                            <strong>Account Created:</strong><br />
                            <asp:Label ID="lblCreatedDate" runat="server" CssClass="text-muted"></asp:Label>
                        </div>
                        <div class="mb-3">
                            <strong>Last Login:</strong><br />
                            <asp:Label ID="lblLastLogin" runat="server" CssClass="text-muted"></asp:Label>
                        </div>
                        <div class="mb-3">
                            <strong>Account Status:</strong><br />
                            <span class="badge badge-success">Active</span>
                        </div>
                    </div>
                </div>

                <div class="card mt-3">
                    <div class="card-header">
                        <h5 class="mb-0"><i class="fas fa-shield-alt me-2"></i>Security Tips</h5>
                    </div>
                    <div class="card-body">
                        <ul class="list-unstyled mb-0">
                            <li class="mb-2"><i class="fas fa-check text-success me-2"></i>Use a strong password</li>
                            <li class="mb-2"><i class="fas fa-check text-success me-2"></i>Keep your email updated</li>
                            <li class="mb-2"><i class="fas fa-check text-success me-2"></i>Don't share your credentials</li>
                            <li class="mb-0"><i class="fas fa-check text-success me-2"></i>Log out when using public computers</li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>