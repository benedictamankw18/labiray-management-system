<%@ Page Title="Take Quiz" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TakeQuiz.aspx.cs" Inherits="Owen.TakeQuiz" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel
        ID="upQuiz"
        runat="server"
        UpdateMode="Conditional">
        <ContentTemplate>
    <h2>Take Quiz</h2>
    <asp:DropDownList ID="ddlQuizzes" runat="server" CssClass="form-control mb-3" AutoPostBack="true" OnSelectedIndexChanged="ddlQuizzes_SelectedIndexChanged"></asp:DropDownList>
    <div id="quizContainer" runat="server">
        <!-- Quiz questions will be rendered here -->
    </div>
    <asp:Button ID="btnSubmitQuiz" runat="server" Text="Submit Quiz" OnClick="btnSubmitQuiz_Click" CssClass="btn btn-primary" Visible="false" />
    <asp:Label ID="lblScore" runat="server" ForeColor="Green" Visible="false"></asp:Label>
    <asp:Label ID="lblDebug" runat="server" ForeColor="Red" Visible="false"></asp:Label>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlQuizzes" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="btnSubmitQuiz" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>