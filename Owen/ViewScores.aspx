<%@ Page Title="View Scores" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewScores.aspx.cs" Inherits="Owen.ViewScores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Your Scores</h2>
    <h3>Quiz Scores</h3>
    <asp:GridView ID="gvQuizScores" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="QuizTitle" HeaderText="Quiz" />
            <asp:BoundField DataField="Score" HeaderText="Score" />
            <asp:BoundField DataField="DateAttempted" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
        </Columns>
    </asp:GridView>
    <h3>Assignment Scores</h3>
    <asp:GridView ID="gvAssignmentScores" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="AssignmentTitle" HeaderText="Assignment" />
            <asp:BoundField DataField="Score" HeaderText="Score" />
            <asp:BoundField DataField="DateSubmitted" HeaderText="Submitted" DataFormatString="{0:yyyy-MM-dd}" />
        </Columns>
    </asp:GridView>
</asp:Content>