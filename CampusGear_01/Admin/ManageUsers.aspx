<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ManageUsers.aspx.cs" Inherits="CampusGear_01.Admin.ManageUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="manage-products">
        <h2>Manage Users</h2>

        <div class="products-header">
            <input type="text" id="searchInput" placeholder="Search For User..." class="form-control" style="width: 300px;" runat="server" />
            <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn-primary"  />
        </div>

        <table class="products-table">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Username</th>
                    <th>First Name</th>
                    <th>Surname</th>
                    <th>Orders</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="RepeatUsers" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("UserID") %></td>
                            <td><%# Eval("Username") %></td>
                            <td>"Something"</td>
                            <td>"Something"</td>

                            <!-- Actions -->
                            <td class="actions">
                                <a href='#' runat="server" class="btn-edit">Delete</a>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
                        <asp:Label ID="lblInfo" runat="server" Text="Label"></asp:Label>
            </tbody>
        </table>
    </div>
</asp:Content>
