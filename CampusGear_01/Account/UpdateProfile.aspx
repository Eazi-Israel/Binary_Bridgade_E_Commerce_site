<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="UpdateProfile.aspx.cs" Inherits="CampusGear_01.Account.UpdateProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="profile-form">
        <div class="form-group">
            <label for="username">Username</label>
            <input type="text" runat="server" id="username" name="username" class="form-control" value="<%# Session["Username"] %>" required="required" />
        </div>

        <div class="form-group">
            <label for="email">Email Address</label>
            <input type="email" id="email" runat="server" name="email" placeholder="Enter your email" class="form-control" value="<%# Session["UserEmail"] %>" required="required" />
        </div>

        <div class="form-group">
            <label for="firstName">First Name: </label>
            <input type="text" id="firstName" runat="server" name="firstName" class="form-control" required="required" />
        </div>
        <div class="form-group">
            <label for="surname">Last Name (Surname): </label>
            <input type="text" id="surname" runat="server" name="surname" class="form-control" required="required" />
        </div>

        <div class="form-group">
            <label for="address">Shipping Address</label>
            <textarea id="address" name="address" runat="server" class="form-control" rows="3" required="required"></textarea>
        </div>

        <div class="form-group">
            <label for="phone">Phone Number</label>
            <input type="tel" id="phone" runat="server" name="phone" class="form-control" required="required" />
        </div>

        <div class="form-group">
            <asp:Button runat="server" ID="btnUpdateProfile" Text="SubmitChanges"/>
        </div>
    </div>
</asp:Content>
