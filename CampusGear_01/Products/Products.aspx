<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="CampusGear_01.Products.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="products-page">
        <div class="product-top">
            <h1>Our Products</h1>

            <div class="controls">
                <input type="text" id="searchInput" placeholder="Search products..." class="form-control" style="width: 300px;" runat="server" />
                <asp:DropDownList ID="categoryFilter" runat="server" AutoPostBack="true" OnSelectedIndexChanged="categoryFilter_SelectedIndexChanged">
                    <asp:ListItem Value="Clothing">Clothing</asp:ListItem>
                    <asp:ListItem Value="Stationary">Stationary</asp:ListItem>
                    <asp:ListItem Value="Electronics">Electronics</asp:ListItem>
                    <asp:ListItem Value="Accessories">Accessories</asp:ListItem>
                </asp:DropDownList>
                <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn-primary" OnClick="btnSearch_Click"/>
                <a href="~/Checkout/ShoppingCart.aspx" runat="server" class="cart-button">View Cart</a>

            </div>
        </div>

        <div class="product-grid" id="productGrid">
            <asp:Repeater ID="RepeatProducts" runat="server" OnItemCommand="RepeatProducts_ItemCommand">
                <ItemTemplate>
                    <div class='product-card'>
                        <img src='<%# ResolveUrl("~/images/") + Eval("ImageURL") %>' alt="Product" />
                        <h3><%# Eval("Name") %></h3>
                        <p>R<%# Eval("Price") %></p>
                        <a href='<%# ResolveUrl("~/Products/ProductDetails.aspx?id=" + Eval("ProductID")) %>' class="product-btn">View Product</a>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
