<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="CustomerProfile.aspx.cs" Inherits="CampusGear_01.Account.CustomerProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="profile-container">
        <h2>Your Profile</h2>

        <div class="profile-form">
            <div id="profileForm" method="post" action="Profile.aspx">
                <div class="form-group">
                    <label for="username">Username</label>
                    <input type="text" id="username" name="username" class="form-control" value="<%# Session["Username"] %>" readonly="readonly" />
                </div>

                <div class="form-group">
                    <label for="email">Email Address</label>
                    <input type="email" id="email" name="email" placeholder="Enter your email" class="form-control" value="<%# Session["UserEmail"] %>" readonly="readonly" />
                </div>

                <div class="form-group">
                    <label for="fullname">Full Name</label>
                    <input type="text" id="fullname" name="fullname" class="form-control" readonly="readonly" />
                </div>

                <div class="form-group">
                    <label for="address">Shipping Address</label>
                    <textarea id="address" name="address" class="form-control" rows="3" readonly="readonly"></textarea>
                </div>

                <div class="form-group">
                    <label for="phone">Phone Number</label>
                    <input type="tel" id="phone" name="phone" class="form-control" readonly="readonly" />
                </div>

                <div class="form-group">
                    <a href="UpdateProfile.aspx" class="btn btn-secondary">Update Profile</a>
                </div>
            </div>
        </div>

        <div class="profile-actions">
            <h3>Account Actions</h3>
            <a href="~/Checkout/OrderHistory.aspx" class="btn btn-secondary">View Order History</a><br />
            <a href="ChangePassword.aspx" class="btn btn-secondary">Change Password</a>
        </div>
    </div>
</asp:Content>
