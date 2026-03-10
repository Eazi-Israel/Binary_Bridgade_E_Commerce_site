<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CampusGear_01.Account.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="auth-container">
        <div class="auth-form">
            <h2>Login to Your Account</h2>

            <!-- Error message area -->
            <div id="errorMessage" class="error-message" style="display: none;"></div>

            <div class="form-group">
                <label for="email">Email Address</label>
                <input type="email" id="email" runat="server" class="form-control" placeholder="Enter your email" required="required" />
            </div>

            <div class="form-group">
                <label for="password">Password</label>
                <input type="password" id="password" runat="server" name="password" class="form-control" placeholder="Enter your password" required="required" />
            </div>

            <div class="form-group">
                <asp:Button runat="server" Text="Login" ID="btnLogin" CssClass="btn btn-primary" OnClick="btnLogin_Click"/>
            </div>

            <div class="auth-links">
                <p>Don't have an account? <a href="Register.aspx">Register here</a></p>
            </div>
        </div>
    </div>
</asp:Content>
