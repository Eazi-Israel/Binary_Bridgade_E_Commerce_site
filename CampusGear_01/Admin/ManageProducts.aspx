<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ManageProducts.aspx.cs" Inherits="CampusGear_01.Admin.ManageProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="manage-products">
        <h2>Manage Products</h2>

        <div class="products-header">
            <input type="text" id="searchInput" placeholder="Search products..." class="form-control" style="width: 300px;" runat="server" />
            <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn-primary" />
            <a href="~/Products/AddProduct.aspx" class="btn btn-secondary" runat="server">+ Add New Product</a>
        </div>

        <table class="products-table">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Name</th>
                    <th>Price</th>
                    <th>Category</th>
                    <th>Stock</th>
                    <th>Active Status</th>
                    <th>Is Featured</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="RepeatProducts" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("ProductID") %></td>
                            <td><%# Eval("Name") %></td>
                            <td>R<%# Eval("Price") %></td>
                            <td><%# Eval("Category") %></td>
                            <td>
                                <!-- Value of Stock-->
                                <%# Eval("Stock") %>
                            </td>
                            <td style='<%# Convert.ToBoolean(Eval("Active")) %> ? "": "color: red"'>
                                <!-- Active Status -->
                                <%# Eval("Active") %>
                            </td>
                            <td>
                                <%# Eval("IsFeatured")%>
                            </td>

                            <!-- Actions -->
                            <td class="actions">
                                <a href='<%# Eval("ProductID", "~/Products/EditProduct.aspx?id={0}") %>' runat="server" class="btn-edit">Edit</a>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>
</asp:Content>
