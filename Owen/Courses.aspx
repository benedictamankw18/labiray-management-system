<%@ Page Title="Courses" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="Owen.Courses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <div class="row">
            <div class="col-md-12">
                <h2><i class="fas fa-book"></i> Available Courses</h2>
                <p class="text-muted">Browse and enroll in available courses</p>
                <hr />

                <!-- Success/Error Messages -->
                <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </asp:Panel>
            </div>
        </div>

        <!-- Courses Grid -->
        <div class="row">
            <div class="col-md-12">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0">All Available Courses</h5>
                    </div>
                    <div class="card-body">
                        <asp:UpdatePanel ID="upCourses" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:GridView ID="gvCourses" runat="server" CssClass="table table-striped table-hover" AutoGenerateColumns="false"
                                    DataKeyNames="CourseId" OnRowCommand="gvCourses_RowCommand" OnRowDataBound="gvCourses_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Course Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCourseName" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Description">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Teacher">
                                            <ItemTemplate>
                                                <asp:Label ID="lblTeacherName" runat="server" Text='<%# Eval("TeacherName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Students Enrolled">
                                            <ItemTemplate>
                                                <asp:Label ID="lblStudentCount" runat="server" Text='<%# Eval("StudentCount") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <asp:Button ID="btnEnroll" runat="server" Text="Enroll" CommandName="Enroll" 
                                                    CommandArgument='<%# Eval("CourseId") %>' CssClass="btn btn-success btn-sm" />
                                                <asp:Button ID="btnViewDetails" runat="server" Text="Details" CommandName="ViewDetails" 
                                                    CommandArgument='<%# Eval("CourseId") %>' CssClass="btn btn-info btn-sm ml-1" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="gvCourses" EventName="RowCommand" />
                            </Triggers>
                        </asp:UpdatePanel>

                        <!-- Empty Data Template -->
                        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center py-4">
                            <i class="fas fa-book fa-3x text-muted mb-3"></i>
                            <h5 class="text-muted">No courses available</h5>
                            <p class="text-muted">Please check back later for new courses.</p>
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>

        <!-- Enrollment Modal -->
        <asp:UpdatePanel ID="upEnrollModal" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="modal fade" id="enrollModal" tabindex="-1" aria-labelledby="enrollModalLabel" aria-hidden="true" data-bs-backdrop="static" data-bs-keyboard="false">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="enrollModalLabel">Enroll in Course</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                                <asp:HiddenField ID="hfSelectedCourseId" runat="server" />
                                <div class="form-group">
                                    <label for="txtEnrollmentCode">Enrollment Code:</label>
                                    <asp:TextBox ID="txtEnrollmentCode" runat="server" CssClass="form-control" placeholder="Enter enrollment code" MaxLength="50"></asp:TextBox>
                                    <small class="form-text text-muted">Enter the enrollment code provided by your instructor</small>
                                </div>
                                <asp:Label ID="lblEnrollMessage" runat="server" ForeColor="Red" CssClass="mt-2 d-block"></asp:Label>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                                <asp:Button ID="btnConfirmEnroll" runat="server" Text="Enroll" CssClass="btn btn-primary" OnClick="btnConfirmEnroll_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <!-- Course Details Modal -->
        <asp:UpdatePanel ID="upDetailsModal" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="modal fade" id="detailsModal" tabindex="-1" aria-labelledby="detailsModalLabel" aria-hidden="true" style="z-index: 1055;">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="detailsModalLabel">Course Details</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-md-12">
                                        <h4><asp:Label ID="lblDetailCourseName" runat="server" Text="Loading..."></asp:Label></h4>
                                        <p class="text-muted">Teacher: <asp:Label ID="lblDetailTeacherName" runat="server" Text="Loading..."></asp:Label></p>
                                        <hr />
                                        <h6>Description:</h6>
                                        <p><asp:Label ID="lblDetailDescription" runat="server" Text="Loading..."></asp:Label></p>
                                        <h6>Enrollment Information:</h6>
                                        <p>Students Enrolled: <asp:Label ID="lblDetailStudentCount" runat="server" Text="Loading..."></asp:Label></p>
                                    </div>
                                </div>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                <asp:Button ID="btnViewStudents" runat="server" Text="View Students" CssClass="btn btn-info" OnClick="btnViewStudents_Click" Visible="false" />
                                <asp:Button ID="btnEnrollFromDetails" runat="server" Text="Enroll in Course" CssClass="btn btn-success" OnClick="btnEnrollFromDetails_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <!-- Modal Management Script -->
    <script type="text/javascript">

    
        $(document).ready(function() {
            // Handle modal events for better cleanup
            $('#enrollModal').on('show.bs.modal', function (e) {
                // Clear any previous messages
                $('#<%= lblEnrollMessage.ClientID %>').text('');
                // Focus on input when modal opens
                setTimeout(function() {
                    $('#<%= txtEnrollmentCode.ClientID %>').focus();
                }, 100);
            });

            $('#enrollModal').on('hidden.bs.modal', function (e) {
                // Clean up when modal is closed
                $('#<%= txtEnrollmentCode.ClientID %>').val('');
                $('#<%= lblEnrollMessage.ClientID %>').text('');
                
                // Remove any leftover backdrops
                $('.modal-backdrop').remove();
                $('body').removeClass('modal-open');
                $('body').css('padding-right', '');
                $('body').css('overflow', '');
            });

            // Handle Enter key in enrollment code input
            $('#<%= txtEnrollmentCode.ClientID %>').keypress(function(e) {
                if (e.which == 13) { // Enter key
                    e.preventDefault();
                    $('#<%= btnConfirmEnroll.ClientID %>').click();
                }
            });
        });

        // Global modal cleanup function
        function cleanupModals() {
            try {
                // Hide any visible modals
                $('.modal').each(function() {
                    const modal = bootstrap.Modal.getInstance(this);
                    if (modal) {
                        modal.hide();
                    }
                });
                
                // Clean up backdrops and body classes
                $('.modal-backdrop').remove();
                $('body').removeClass('modal-open');
                $('body').css('padding-right', '');
                $('body').css('overflow', '');
            } catch (e) {
                console.error('Error in cleanupModals:', e);
            }
        }
    </script>
</asp:Content>