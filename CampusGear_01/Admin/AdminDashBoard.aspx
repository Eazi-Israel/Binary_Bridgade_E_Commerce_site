<%@ Page Title="Admin Dash Board" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AdminDashBoard.aspx.cs" Inherits="CampusGear_01.Admin.AdminDashBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="admin-dashboard">
        <h2>Admin Dashboard</h2>

        <div class="dashboard-stats">
            <div class="stat-card">
                <div class="stat-icon">💰</div>
                <div class="stat-info">
                    <h3 id="totalRevenue" runat="server">something here</h3>
                    <p>Total Revenue</p>
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-icon">📦</div>
                <div class="stat-info">
                    <h3 id="totalOrders" runat="server">something here</h3>
                    <p>Total Orders</p>
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-icon">👥</div>
                <div class="stat-info">
                    <h3 id="registeredUsers" runat="server"></h3>
                    <p>Registered Users</p>
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-icon">🛍️</div>
                <div class="stat-info">
                    <h3 id="totalProducts" runat="server"></h3>
                    <p>Total Products</p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
