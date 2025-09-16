<%@ Page Title="Create Quiz" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CreateQuiz.aspx.cs" Inherits="Owen.CreateQuiz" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript">
        function confirmQuizSave() {
            // Show saving indicator
            document.getElementById('<%= btnSaveQuiz.ClientID %>').value = 'Saving...';
            document.getElementById('<%= btnSaveQuiz.ClientID %>').disabled = true;
            
            // Return true to allow normal form submission
            return true;
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Create Quiz</h2>
    <div class="form-group">
        <label for="ddlCourses">Course:</label>
        <asp:DropDownList ID="ddlCourses" runat="server" CssClass="form-control"></asp:DropDownList>
    </div>
    <div class="form-group">
        <label for="txtTitle">Quiz Title:</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    <asp:UpdatePanel ID="upQuestions" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="questionsContainer" runat="server">
                <!-- Questions will be added here -->
            </div>
            <asp:Button ID="btnAddQuestion" runat="server" Text="Add Question" OnClick="btnAddQuestion_Click" CssClass="btn btn-secondary" />
            <br /><br />
            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success mt-2" Visible="false"></asp:Label>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnAddQuestion" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnSaveQuiz" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
    <br />
    <asp:Button ID="btnSaveQuiz" runat="server" Text="Save Quiz" OnClick="btnSaveQuiz_Click" CssClass="btn btn-primary" />
</asp:Content>