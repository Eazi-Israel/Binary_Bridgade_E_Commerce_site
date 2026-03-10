<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="CampusGear_01.Checkout.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="checkout-page">
        <h2>Checkout</h2>

        <div class="checkout-container">
            <div class="shipping-form">
                <h3>Shipping Information</h3>
                <div class="form-group">
                    <label for="fullname">Full Name</label>
                    <input type="text" id="fullname" name="fullname" class="form-control" required="required" />
                </div>

                <div class="form-group">
                    <label for="email">Email</label>
                    <input type="email" id="email" name="email" class="form-control" required="required" />
                </div>

                <div class="form-group">
                    <label for="address">Shipping Address</label>
                    <textarea id="address" name="address" class="form-control" rows="3" required="required"></textarea>
                </div>

                <div class="form-group">
                    <label for="city">City</label>
                    <input type="text" id="city" name="city" class="form-control" required="required" />
                </div>

                <div class="form-group">
                    <label for="postalcode">Postal Code</label>
                    <input type="text" id="postalcode" name="postalcode" class="form-control" required="required" />
                </div>

                <div class="form-group">
                    <label for="phone">Phone Number</label>
                    <input type="tel" id="phone" name="phone" class="form-control" required="required" />
                </div>

                <div class="form-group">
                    <asp:Button runat="server" ID="btnPlaceOrder" Text="Place Order" CssClass="btn btn-primary" OnClick="btnPlaceOrder_Click" />
                </div>
            </div>

            <div class="order-summary">
                <h3>Order Summary</h3>
                <div class="summary-items">
                    <div class="summary-item">
                        <span>University Hoodie</span>
                        <span>R299.99</span>
                    </div>
                    <div class="summary-item">
                        <span>College Notebook</span>
                        <span>R49.99</span>
                    </div>
                </div>
                <div class="summary-total">
                    <strong>Total: R349.98</strong>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
