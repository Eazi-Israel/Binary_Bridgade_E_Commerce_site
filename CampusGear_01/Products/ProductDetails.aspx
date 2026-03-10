<%@ Page Title="Product Details" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="CampusGear_01.Products.ProductDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="product-details">
        <div id="productDetailContainer">
            <div class="detail-card">
                <asp:Repeater ID="RepeatProductDetails" runat="server">
                    <ItemTemplate>
                        <img src="<%# ResolveUrl("~/images/") + Eval("ImageURL") %>" alt="<%# Eval("Name") %>">
                        <div class="detail-info">
                            <h1><%# Eval("Name") %></h1>
                            <p class="price">R<%# Eval("Price") %></p>
                            <p><%# Eval("Description") %></p>
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" Visible="false"></asp:Label>
                            <asp:ScriptManager ID="AlertCart" runat="server"></asp:ScriptManager>
                            <asp:Button runat="server" ID="btnAddToCart" Text="Add To Cart" OnClick="btnAddToCart_Click"/>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

            </div>
        </div>
    </div>
</asp:Content>
