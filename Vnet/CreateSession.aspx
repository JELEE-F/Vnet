<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CreateSession.aspx.cs" Inherits="CreateSession" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div id="CSform">

        <h1 id="CSformTitle">Create Session</h1>

        <div>City</div>
        <div><asp:DropDownList ID="CScity" runat="server" ClientIDMode="Static"></asp:DropDownList></div>
        <div><asp:Label ID="lblCityError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>Address</div>
        <div><asp:TextBox ID="CSaddress" runat="server" ClientIDMode="Static"></asp:TextBox></div>
        <div><asp:Label ID="lblAddressError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>Message</div>
        <div><asp:TextBox ID="CSmessage" runat="server" TextMode="MultiLine" Rows="5" Columns="40" ClientIDMode="Static"></asp:TextBox></div>
        <div><asp:Label ID="lblMessageError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>Max participants</div>
        <div><asp:TextBox ID="CSmaxParticipants" runat="server" ClientIDMode="Static"></asp:TextBox></div>
        <div><asp:Label ID="lblMaxParticipantsError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>Start date and time</div>
        <div>
            <asp:TextBox ID="CSstartDate" runat="server" TextMode="Date" ClientIDMode="Static"></asp:TextBox>
            <asp:TextBox ID="CSstartTime" runat="server" TextMode="Time" ClientIDMode="Static"></asp:TextBox>
        </div>
        <div><asp:Label ID="lblStartError" runat="server" ForeColor="Red"></asp:Label></div>

        <div>End date and time</div>
        <div>
            <asp:TextBox ID="CSendDate" runat="server" TextMode="Date" ClientIDMode="Static"></asp:TextBox>
            <asp:TextBox ID="CSendTime" runat="server" TextMode="Time" ClientIDMode="Static"></asp:TextBox>
        </div>
        <div><asp:Label ID="lblEndError" runat="server" ForeColor="Red"></asp:Label></div>

        <div><asp:Button ID="btnCreate" runat="server" Text="Create" OnClick="btnCreate_Click" ClientIDMode="Static" /></div>

    </div>
</asp:Content>