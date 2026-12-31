<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MyVolunteering.aspx.cs" Inherits="MyVolunteering" %>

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
            width: 130px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div>
        <h1 id="MVtitle">My Volunteering</h1>
    </div>

    <asp:DataList ID="DataListMyVolunteering" runat="server" RepeatColumns="3" CellPadding="10" CellSpacing="10" DataKeyField="ID"
        OnItemCommand="DataListMyVolunteering_ItemCommand"
        OnItemDataBound="DataListMyVolunteering_ItemDataBound">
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
                    <td class="title">Association Num: </td>
                    <td><%# Eval("AssociationNum") %></td>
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
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="Edit" />
                        <asp:Button ID="btnViewSessions" runat="server" Text="View Sessions" CommandName="ViewSessions" />
                        <asp:LinkButton ID="lnkCreateSession" runat="server" Text="Create Session" CommandName="CreateSession" />
                    </td>
                </tr>
            </table>
        </ItemTemplate>
        <EditItemTemplate>
            <table class="volunteer-card">
                <tr>
                    <td class="title">Title: </td>
                    <td><asp:TextBox ID="txtEditTitle" runat="server" Text='<%# Eval("Title") %>'></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2"><asp:Label ID="lblEditTitleError" runat="server" ForeColor="Red"></asp:Label></td>
                </tr>
                <tr>
                    <td class="title">Type: </td>
                    <td><asp:DropDownList ID="ddlEditType" runat="server"></asp:DropDownList></td>
                </tr>
                <tr>
                    <td colspan="2"><asp:Label ID="lblEditTypeError" runat="server" ForeColor="Red"></asp:Label></td>
                </tr>
                <tr>
                    <td class="title">Description: </td>
                    <td><asp:TextBox ID="txtEditDescription" runat="server" TextMode="MultiLine" Rows="3" Columns="30" Text='<%# Eval("Description") %>'></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2"><asp:Label ID="lblEditDescriptionError" runat="server" ForeColor="Red"></asp:Label></td>
                </tr>
                <tr>
                    <td class="title">Min Age: </td>
                    <td><asp:TextBox ID="txtEditMinAge" runat="server" Text='<%# Eval("MinAge") %>'></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2"><asp:Label ID="lblEditMinAgeError" runat="server" ForeColor="Red"></asp:Label></td>
                </tr>
                <tr>
                    <td class="title">Association Num: </td>
                    <td><asp:TextBox ID="txtEditAssociationNum" runat="server" Text='<%# Eval("AssociationNum") %>'></asp:TextBox></td>
                </tr>
                <tr>
                    <td colspan="2"><asp:Label ID="lblEditAssociationError" runat="server" ForeColor="Red"></asp:Label></td>
                </tr>
                <tr>
                    <td class="title">Requires Training: </td>
                    <td><asp:CheckBox ID="chkEditTraining" runat="server" Checked='<%# Convert.ToBoolean(Eval("RequiresTraining")) %>' /></td>
                </tr>
                <tr>
                    <td class="title">Active: </td>
                    <td><asp:CheckBox ID="chkEditActive" runat="server" Checked='<%# Convert.ToBoolean(Eval("Active")) %>' /></td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnUpdate" runat="server" Text="Update" CommandName="Update" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CommandName="Cancel" />
                    </td>
                </tr>
            </table>
        </EditItemTemplate>
    </asp:DataList>

</asp:Content>