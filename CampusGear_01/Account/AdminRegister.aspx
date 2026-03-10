<%@ Page Title="Admin Register" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AdminRegister.aspx.cs" Inherits="CampusGear_01.Account.AdminRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="auth-container">
        <div class="auth-form">
            <h2>Create Admin Account</h2>

            <!-- Error message area -->
            <div id="errorMessage" class="error-message" style="display: none;"></div>

            <div class="form-group">
                <label for="username">Username</label>
                <input type="text" runat="server" id="username" name="username" class="form-control" placeholder="Choose a username" required="required" />
            </div>

            <div class="form-group">
                <label for="email">Email Address</label>
                <input type="email" runat="server" id="email" name="email" class="form-control" placeholder="Enter your email" required="required" />
            </div>

            <div class="form-group">
                <label for="password">Password</label>
                <input type="password" runat="server" id="password" name="password" class="form-control" placeholder="Create a password" required="required" />
            </div>

            <div class="form-group">
                <label for="confirmPassword">Confirm Password</label>
                <input type="password" runat="server" id="confirmPassword" name="confirmPassword" class="form-control" placeholder="Confirm your password" required="required" />
            </div>

            <div class="form-group">
                <asp:Button runat="server" ID="btnAdminRegister" Text="Create Admin Account" CssClass="btn btn-primary"/>
            </div>
        </div>
    </div>
</asp:Content>
