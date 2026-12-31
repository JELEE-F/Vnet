<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Sessions.aspx.cs" Inherits="Sessions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        table.session-card {
            border: 1px solid black;
            padding: 8px;
        }
        table.session-card td {
            padding: 4px;
        }
        table.session-card .title {
            font-weight: bold;
            width: 130px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div>
        <h1 id="SStitle">Sessions</h1>
    </div>

    <asp:DataList ID="DataListSessions" runat="server" RepeatColumns="3" CellPadding="10" CellSpacing="10" DataKeyField="ID"
        OnItemCommand="DataListSessions_ItemCommand">
        <ItemTemplate>
            <table class="session-card">
                <tr>
                    <td class="title">City: </td>
                    <td><%# Eval("CityName") %></td>
                </tr>
                <tr>
                    <td class="title">Address: </td>
                    <td><%# Eval("Address") %></td>
                </tr>
                <tr>
                    <td class="title">Message: </td>
                    <td><%# Eval("Message") %></td>
                </tr>
                <tr>
                    <td class="title">Start: </td>
                    <td><%# Convert.ToDateTime(Eval("SessionStartDate")).ToString("dd/MM/yyyy HH:mm") %></td>
                </tr>
                <tr>
                    <td class="title">End: </td>
                    <td><%# Convert.ToDateTime(Eval("SessionEndsDate")).ToString("dd/MM/yyyy HH:mm") %></td>
                </tr>
                <tr>
                    <td class="title">Max Participants: </td>
                    <td><%# Eval("MaxParticipants") %></td>
                </tr>
                <tr>
                    <td class="title">Active: </td>
                    <td><%# Convert.ToBoolean(Eval("Active")) ? "Yes" : "No" %></td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnSignup" runat="server" Text="Sign Up" CommandName="Signup" />
                    </td>
                </tr>
            </table>
        </ItemTemplate>
    </asp:DataList>

</asp:Content>