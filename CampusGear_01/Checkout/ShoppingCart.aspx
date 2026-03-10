<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ShoppingCart.aspx.cs" Inherits="CampusGear_01.Checkout.ShoppingCart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="cart-page">
        <h1>Your Shopping Cart</h1>

        <div id="cartItemsContainer">
            <asp:Repeater ID="RepeatCartItems" runat="server">
                <ItemTemplate>
                    <div class="cart-item">
                        <img src="<%# ResolveUrl("Product.ImageURL") %>" alt="<%# Eval("Product.Name") %>" />
                        ResolveUrl("~/images/" + Eval("ImageURL"))
                        <div class="cart-item-info">
                            <h3><%# Eval("Product.Name") %></h3>
                            <p id="displayPrice">R<%# Eval("UnitPrice") %> each</p>
                        </div>
                        <div class="cart-item-controls">
                            <input type="number" id="quantity" min="1" runat="server" />
                            <p id="itemTotal"></p>
                            <asp:HiddenField ID="hfCartItemId" runat="server" Value='<%# Eval("CartItemID") %>'></asp:HiddenField>
                            <asp:Button runat="server" Text="Remove From Cart" ID="btnRemoveItem"/>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <div id="lblcartTotal" style="margin-top: 2rem; font-weight: bold; font-size: 1.2rem;" runat="server"></div>
        <a href="Checkout.aspx" runat="server" class="cta-button" id="checkoutButton" style="display: none; margin-top: 1rem;">Proceed to Checkout --></a>
    </div>
</asp:Content>
