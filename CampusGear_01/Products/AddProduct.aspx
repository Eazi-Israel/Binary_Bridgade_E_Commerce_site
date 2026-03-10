<%@ Page Title="Add Product" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="AddProduct.aspx.cs" Inherits="CampusGear_01.Products.AddProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="auth-container">
        <div class="auth-form">
            <h2>Add New Product</h2>

            <!-- Error message area -->
            <div id="errorMessage" class="error-message" style="display: none;"></div>

            <div class="form-group">
                <label for="name">Name of Product</label>
                <input type="text" id="name" runat="server" class="form-control" placeholder="Enter the Name of Product" required="required" />
            </div>

            <div class="form-group">
                <label for="description">Description</label>
                <textarea name="description" style="overflow:hidden" id="description" rows="10" cols="60" runat="server"></textarea>
            </div>

            <div class="form-group">
                <label for="imgURL">Image URL</label>
                <input type="text" id="imgURL" name="imgURL" runat="server" class="form-control" placeholder="Example 'google.com'" required="required" />
            </div>

            <div class="form-group">
                <label for="price">Product Category</label>
                <select id="categoryFilter" runat="server">
                    <option value="Clothing">Clothing</option>
                    <option value="Stationary">Stationary</option>
                    <option value="Electronics">Electronics</option>
                    <option value="Accessories">Accessories</option>
                </select>
            </div>

            <div class="form-group">
                <label for="price">Price</label>
                <input type="text" id="price" name="price" runat="server" class="form-control" placeholder="Enter the Price of the Product" required="required" />
            </div>

            <div class="form-group">
                <label for="stock">Available in Stock</label>
                <input type="number" id="stock" name="stock" runat="server" class="form-control" placeholder="Enter How Many is Available in Stock" required="required" />
            </div>

            <div class="form-group">
                <label for="featured">Featured</label>
                <input type="number" id="featured" name="featured" runat="server" class="form-control" placeholder="Enter 0 - Not Featured || 1 - Is Featured" min="0" max="1" required="required" />
            </div>

            <div class="form-group">
                <label for="discount">Discount Percent</label>
                <input type="number" id="discount" name="discount" runat="server" class="form-control" placeholder="Enter The Discount Percentage % of the Product" min="0" max="90" required="required" />
            </div>

            <div class="form-group">
                <asp:Button runat="server" ID="btnAdd" Text="Add Product" CssClass="btn btn-primary" OnClick="btnAdd_Click"/>
            </div>
        </div>
    </div>
</asp:Content>
