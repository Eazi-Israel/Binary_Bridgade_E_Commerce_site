<%@ Page Title="Order History" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="OrderHistory.aspx.cs" Inherits="CampusGear_01.Checkout.OrderHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .order-history-container {
            padding: 20px;
        }
        .invoice-block {
            border: 1px solid #ccc;
            border-radius: 8px;
            margin-bottom: 20px;
            padding: 15px;
            background: #fafafa;
        }
        .invoice-header {
            font-weight: bold;
            margin-bottom: 10px;
        }
        .items-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 10px;
        }
        .items-table th, .items-table td {
            border: 1px solid #ddd;
            padding: 8px;
            text-align: center;
        }
        .items-table th {
            background: #f0f0f0;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="order-history-container">
        <h2>Your Order History</h2>

        <asp:Literal ID="litHistoryInfo" runat="server"></asp:Literal>

        <asp:Repeater ID="rptOrders" runat="server">
            <ItemTemplate>
                <div class="invoice-block">
                    <div class="invoice-header">
                        Order #<%# Eval("InvoiceID") %>  
                        | Date: <%# Eval("InvoiceDate", "{0:yyyy-MM-dd}") %>  
                        | Total: R<%# Eval("TotalAmount", "{0:F2}") %>
                    </div>

                    <asp:Repeater ID="rptItems" runat="server" DataSource='<%# Eval("Items") %>'>
                        <HeaderTemplate>
                            <table class="items-table">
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
                                <td>
                                    R<%# (Convert.ToDecimal(Eval("Quantity")) * Convert.ToDecimal(Eval("UnitPrice"))) %>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                                </tbody>
                            </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
