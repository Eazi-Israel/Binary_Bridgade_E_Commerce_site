<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="OrderConfirmation.aspx.cs" Inherits="CampusGear_01.Checkout.OrderConfirmation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="confirmation-page">
        <div class="confirmation-container">
            <div class="confirmation-icon">✅</div>
            <h2>Order Confirmed!</h2>
            <p class="confirmation-message">Thank you for your purchase. Your order has been successfully placed.</p>

            <div class="order-details">
                <h3>Order Details</h3>
                <p><strong>Order Number:</strong> #ORD-<asp:Label ID="lblOrderNumber" runat="server" /></p>
                <p><strong>Order Date:</strong> <asp:Label ID="lblOrderDate" runat="server" /></p>
                <p><strong>Total Amount:</strong> <asp:Label ID="lblTotal" runat="server" /></p>
            </div>

            <h3>Items in Your Order</h3>
            <asp:Repeater ID="rptOrderItems" runat="server">
                <HeaderTemplate>
                    <table class="table table-striped">
                        <thead>
                            <tr>
                                <th>Product ID</th>
                                <th>Quantity</th>
                                <th>Unit Price</th>
                                <th>Subtotal</th>
                            </tr>
                        </thead>
                        <tbody>
                </HeaderTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("ProductID") %></td>
                        <td><%# Eval("Quantity") %></td>
                        <td>R<%# Eval("UnitPrice", "{0:F2}") %></td>
                        <td>R<%# (Convert.ToDecimal(Eval("Quantity")) * Convert.ToDecimal(Eval("UnitPrice"))) %></td>
                    </tr>
                </ItemTemplate>
                <FooterTemplate>
                        </tbody>
                    </table>
                </FooterTemplate>
            </asp:Repeater>

            <div class="confirmation-actions">
                <a href="~/Products/Products.aspx" class="btn btn-primary">Continue Shopping</a>
                <a href="~/Checkout/OrderHistory.aspx" class="btn btn-secondary">View Order History</a>
            </div>

            <p class="support-text">Have questions about your order? <a href="~/Home/Contact.aspx">Contact support</a></p>
        </div>
    </div>
</asp:Content>
