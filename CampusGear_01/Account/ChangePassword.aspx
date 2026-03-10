<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="CampusGear_01.Account.ChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="auth-container">
        <div class="auth-form">
            <h2>Change Your Password Here</h2>

            <!-- Error message area -->
            <div id="errorMessage" class="error-message" style="display: none;">
            </div>

            <div class="form-group">
                <label for="currentPassword">Enter Your Current Password</label>
                <input type="password" id="currentPassword" name="currentPassword" runat="server" class="form-control" placeholder="Enter your current Password" required="required" />
            </div>

            <div class="form-group">
                <label for="newPassword">Enter Your New Password</label>
                <input type="password" id="newPassword" runat="server" name="newPassword" class="form-control" placeholder="Enter your new password" required="required" />
            </div>

            <div class="form-group">
                <label for="confirmPassword">Confirm Your New Password</label>
                <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Visible="false"></asp:Label>
                <input type="password" id="confirmPassword" runat="server" name="confirmPassword" class="form-control" placeholder="Confirm New Password" required="required" />
            </div>

            <div class="form-group">
                <asp:Button runat="server" Text="Change Password" ID="btnChangePassword" CssClass="btn btn-primary"/>
            </div>
        </div>
    </div>
</asp:Content>
