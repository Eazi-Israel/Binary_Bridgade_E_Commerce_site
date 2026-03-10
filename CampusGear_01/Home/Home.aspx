<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="CampusGear_01.Home.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="homepage">
        <section class="hero">
            <h1>Welcome <i id="username" runat="server"></i>to CampusGear</h1>
            <p>Your one-stop shop for university merchandise and supplies.</p>
        </section>

        <section class="featured-products">
            <h2>Featured Products</h2>
            <div class="product-grid" id="prodGrid" runat="server">
                <asp:Repeater ID="RepeatFeatured" runat="server">
                    <ItemTemplate>
                            <div class='product-card'>
                            <img src="<%# ResolveUrl("~/images/" + Eval("ImageURL")) %>" alt='#' />
                            <h3><%# Eval("Name") %></h3>
                            <p><%# Eval("Price") %></p>
                            <a href='<%# Eval("ProductID", "~/Products/ProductDetails.aspx?id={0}") %>' class='product-btn' runat='server'>View Product</a>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </section>

    </div>
</asp:Content>
