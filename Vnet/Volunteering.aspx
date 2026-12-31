<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Volunteering.aspx.cs" Inherits="Volunteering" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        table.volunteer-card {
            border: 1px solid black;
            padding: 8px;
        }
        table.volunteer-card td {
            padding: 4px;
        }
        table.volunteer-card .title {
            font-weight: bold;
            width: 110px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div>
        <h1 id="VLtitle">Volunteering</h1>
    </div>

    <asp:TextBox ID="VLtxtTitle" runat="server" placeholder="Search by title" ClientIDMode="Static"></asp:TextBox>
    <asp:TextBox ID="VLtxtMinAge" runat="server" TextMode="Number" placeholder="Your age" ClientIDMode="Static"></asp:TextBox>
    <asp:TextBox ID="VLtxtRating" runat="server" TextMode="Number" placeholder="Min rating" ClientIDMode="Static"></asp:TextBox>

    <asp:CheckBox ID="VLchkHideTraining" runat="server" Text="Hide works that require training" ClientIDMode="Static" />
    <asp:CheckBox ID="VLchkIncludeInactive" runat="server" Text="Include inactive" ClientIDMode="Static" />

    <asp:Button ID="VLbtnFilter" runat="server" Text="Filter" OnClick="btnFilter_Click" ClientIDMode="Static" />
    <asp:Button ID="VLbtnClear" runat="server" Text="Clear" OnClick="btnClear_Click" ClientIDMode="Static" />
    <br />
    <br />

    <asp:DataList ID="DataListVolunteering" runat="server" RepeatColumns="3" CellPadding="10" CellSpacing="10" DataKeyField="ID" OnItemCommand="DataListVolunteering_ItemCommand">
        <ItemTemplate>
            <table class="volunteer-card">
                <tr>
                    <td class="title">Title: </td>
                    <td><%# Eval("Title") %></td>
                </tr>
                <tr>
                    <td class="title">Type: </td>
                    <td><%# Eval("TypeName") %></td>
                </tr>
                <tr>
                    <td class="title">Description: </td>
                    <td><%# Eval("Description") %></td>
                </tr>
                <tr>
                    <td class="title">Min Age: </td>
                    <td><%# Eval("MinAge") %></td>
                </tr>
                <tr>
                    <td class="title">Rating: </td>
                    <td><%# Eval("Rating") %></td>
                </tr>
                <tr>
                    <td class="title">Requires Training: </td>
                    <td><%# Convert.ToBoolean(Eval("RequiresTraining")) ? "Yes" : "No" %></td>
                </tr>
                <tr>
                    <td class="title">Active: </td>
                    <td><%# Convert.ToBoolean(Eval("Active")) ? "Yes" : "No" %></td>
                </tr>
                <tr>
                    <td class="title">Image: </td>
                    <td><asp:Image ID="imgVolunteer" runat="server" ImageUrl='<%# Eval("Image") %>' Visible='<%# Eval("Image").ToString() != "" %>' Width="200" /></td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnSessions" runat="server" Text="View Sessions" CommandName="viewSessions" />
                    </td>
                </tr>
            </table>
        </ItemTemplate>
    </asp:DataList>

</asp:Content>