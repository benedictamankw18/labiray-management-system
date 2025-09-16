<%@ Page Title="View Resources" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ViewResources.aspx.cs" Inherits="Owen.ViewResources" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Course Resources</h2>
    <asp:DropDownList ID="ddlCourses" runat="server" CssClass="form-control mb-3" AutoPostBack="true" OnSelectedIndexChanged="ddlCourses_SelectedIndexChanged"></asp:DropDownList>
    <asp:GridView ID="gvResources" runat="server" CssClass="table table-striped" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="Title" HeaderText="Title" />
            <asp:BoundField DataField="ResourceType" HeaderText="Type" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:HyperLink ID="hlDownload" runat="server" Text="Download" NavigateUrl='<%# Eval("FilePath") %>' Target="_blank"></asp:HyperLink>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>