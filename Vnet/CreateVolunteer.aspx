<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CreateVolunteer.aspx.cs" Inherits="CreateVolunteer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div id="CVform">

        <h1 id="CVformTitle">Create Volunteering</h1>

        <div>Title</div>
        <div><asp:TextBox ID="CVtitle" runat="server" ClientIDMode="Static"></asp:TextBox></div>
        <div><asp:Label ID="lblTitleError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>Description</div>
        <div><asp:TextBox ID="CVdescription" runat="server" TextMode="MultiLine" Rows="5" Columns="40" ClientIDMode="Static"></asp:TextBox></div>
        <div><asp:Label ID="lblDescriptionError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>Type</div>
        <div><asp:DropDownList ID="CVtype" runat="server" ClientIDMode="Static"></asp:DropDownList></div>
        <div><asp:Label ID="lblTypeError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>Minimum age</div>
        <div><asp:TextBox ID="CVminAge" runat="server" ClientIDMode="Static"></asp:TextBox></div>
        <div><asp:Label ID="lblMinAgeError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>Association number (9 digits, optional)</div>
        <div><asp:TextBox ID="CVassociationNum" runat="server" ClientIDMode="Static"></asp:TextBox></div>
        <div><asp:Label ID="lblAssociationError" runat="server" ForeColor="Red"></asp:Label></div>

        <div><asp:CheckBox ID="CVrequiresTraining" runat="server" Text="Requires training" /></div>

        <div>Image (optional)</div>
        <div><asp:FileUpload ID="CVimage" runat="server" ClientIDMode="Static" /></div>
        <div><asp:Label ID="lblImageError" runat="server" ForeColor="Red"></asp:Label></div>

        <div><asp:Button ID="btnCreate" runat="server" Text="Create" OnClick="btnCreate_Click" ClientIDMode="Static" /></div>

    </div>
</asp:Content>