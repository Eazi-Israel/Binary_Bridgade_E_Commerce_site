using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using UserService.DTOCollection;

namespace UserService
{
    [ServiceContract]
    public interface IUserService
    {

        //------------------------------------- User Accounts -----------------------------------------------------
        /// <summary>
        /// A Function which Registers a User in the Service Database using the parameters below
        /// </summary>
        /// <param name="username"></param>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <param name="userType"></param>
        /// <returns>True after a successful registration; otherwise false</returns>
        [OperationContract]
        bool isRegistered(string username, string email, string password, string userType);


        /// <summary>
        /// A Function that Validates a User's Email and Password that are stored in the Database
        /// if they have already register
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns>A UserDTO to the client</returns>
        [OperationContract]
        UserDTO LogIn(string email, string password);

        /// <summary>
        /// A Function that Checks the User ID of a particular user in the Service Database
        /// And If it finds Gives the client the User's information
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>A User DTO (Data Transfer Object) to the client with the User's necessary Information</returns>
        [OperationContract]
        UserDTO GetUserById(int userId);

        /// <summary>
        /// A Function which Changes the Password a User in the Service Database
        /// It First Checks for the User's ID and Gets the New Password to Replace the Old One
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="newPassword"></param>
        /// <returns>True when A User's Password is Successfully Changed; otherwise False</returns>
        [OperationContract]
        bool ChangePassword(int userId, string newPassword);

        /// <summary>
        /// A Function which Deletes a User's Data From the Service Database
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>True if Account Has Successfully Deleted; otherwise false</returns>
        [OperationContract]
        bool DeleteAccount(int userId);

        /// <summary>
        /// A Function which Gets the Number of Registered Customer Users in the Service Database
        /// </summary>
        /// <returns>The Number of Registered Customer Users</returns>
        [OperationContract]
        int GetRegisteredUsers();

        //--------------------------------------------- Products ---------------------------------------------------------------

        /// <summary>
        /// A Function which Returns All the Products (Active or Not) Stored in the Service Database
        /// </summary>
        /// <returns>A List of Product DTOs</returns>
        [OperationContract]
        List<ProductDTO> GetAllProducts();

        /// <summary>
        /// Gets a Particular Product From Their Product ID
        /// </summary>
        /// <param name="productId"></param>
        /// <returns>A Product DTO of A Product from their Product ID</returns>
        [OperationContract]
        ProductDTO GetProductById(int productId);

        /// <summary>
        /// A Function which Gets the Number of Products Stored in the Service Database
        /// </summary>
        /// <returns>The NUmber of Products in the Service Database</returns>
        [OperationContract]
        int GetNumProducts();

        /// <summary>
        /// Add A New Product Into the Service Database
        /// </summary>
        /// <param name="productDTO"></param>
        /// <returns>True when Product Is Successfully Added; otherwise False</returns>
        [OperationContract]
        bool AddProduct(ProductDTO productDTO);

        /// <summary>
        /// Updates a Product's Information in the Service Database
        /// </summary>
        /// <param name="updatedProduct"></param>
        /// <returns>True when Product Is Updated Successfully; otherwise false</returns>
        [OperationContract]
        bool UpdateProduct(ProductDTO updatedProduct);

        [OperationContract]
        bool DeleteProduct(int productId);

        //--------------------------------- Shopping Cart & Cart Items -----------------------------------------------------------

        /// <summary>
        /// Creates a Cart in the Service Database and Returns back Information of the Cart After Insertion
        /// </summary>
        /// <param name="cartDTO"></param>
        /// <returns>A Shopping Cart's DTO</returns>
        [OperationContract]
        ShoppingCartDTO initializeCart(ShoppingCartDTO cart);

        /// <summary>
        /// Uses A Unique Cart Token To Get a Particular Shopping Cart
        /// </summary>
        /// <param name="cartToken"></param>
        /// <returns>The Shopping Cart's Gotten From the Cart Token</returns>
        [OperationContract]
        ShoppingCartDTO GetCartByToken(string cartToken);

        /// <summary>
        /// Uses A Cart ID to Get A Particular Shopping Cart
        /// </summary>
        /// <param name="cartId"></param>
        /// <returns>The Shopping Cart DTO</returns>
        [OperationContract]
        ShoppingCartDTO GetCartById(int cartId);

        /// <summary>
        /// Uses A User ID to Get A Particular Shopping Cart
        /// </summary>
        /// <param name="cartId"></param>
        /// <returns>The Shopping Cart DTO</returns>
        [OperationContract]
        ShoppingCartDTO GetCartByUserId(int userId);

        /// <summary>
        /// Checks If User Has A Cart Assigned To Them
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>True If User Does Indeed Have A Cart Already; otherwise False</returns>
        [OperationContract]
        bool UserHasCart(int userId);

        /// <summary>
        /// For Convenience To Reassign A Cart to A User After User Logins Or Stuff
        /// </summary>
        /// <param name="cartId"></param>
        /// <param name="userId"></param>
        /// <returns>True when A Cart Is Successfully Updated; otherwise False</returns>
        [OperationContract]
        bool UpdateCart(int cartId, int userId);

        /// <summary>
        /// Gets All The Items Stored in A Shopping Cart
        /// </summary>
        /// <param name="cartId"></param>
        /// <returns>A List of Items Fromt the Cart</returns>
        [OperationContract]
        List<CartItemDTO> GetCartItems(int cartId);

        /// <summary>
        /// Add A Product Item To A User's Cart
        /// </summary>
        /// <param name="cartItem"></param>
        /// <returns>True when An Item is Successfully Added To A Cart; otherwise False</returns>
        [OperationContract(Name = "AddToCart")]
        bool AddToCart(CartItemDTO cartItem);

        /// <summary>
        /// Adds A Product Item to A Specified Cart Using the Cart ID
        /// </summary>
        /// <param name="cartId"></param>
        /// <param name="cartItem"></param>
        /// <returns>True When A Cart Item Is Successfully Added To New Cart</returns>
        [OperationContract(Name = "CartTransfer")]
        bool AddToCart(int cartId, CartItemDTO cartItem);

        /// <summary>
        /// Checks If A Product Item is Already in a User's Shopping Cart
        /// </summary>
        /// <param name="cartId"></param>
        /// <param name="productId"></param>
        /// <returns>True If A Cart Item Is Already In A Cart</returns>
        [OperationContract]
        bool AlreadyInCart(int cartId, int productId);

        /// <summary>
        /// Merges Two Carts With Their Items Into One Cart
        /// </summary>
        /// <param name="previousCartId"></param>
        /// <param name="newCartId"></param>
        /// <returns>True when Carts Have Successfully Merge; otherwise False</returns>
        [OperationContract]
        bool MergeCarts(int previousCartId, int newCartId);

        /// <summary>
        /// A Function which Deletes A Cart Item From a Cart Using It's Cart Item Id
        /// </summary>
        /// <param name="cartItemId"></param>
        /// <returns>True when Cart Item is Successfully Deleted From Cart</returns>
        [OperationContract]
        bool RemoveCartItem(int cartItemId);

        //---------------------------------------- Invoice & Invoice Items -------------------------------------------

        /// <summary>
        /// A Function which Generates Invoice Information After a User Has Finalised Their Purchase
        /// The Invoice is Generated From the Shopping Cart and All the Product Items Bought
        /// Basically it creates and stores an Invoice in the Service Database
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>An Invoice DTO</returns>
        [OperationContract]
        InvoiceDTO CreateInvoice(int userId);

        [OperationContract]
        List<UserDTO> GetAllUsers();

        [OperationContract]
        bool UpdateUser(UserDTO user);

        [OperationContract]
        List<InvoiceDTO> GetInvoicesByUserId(int userId);

        [OperationContract]
        InvoiceDTO GetInvoiceById(int invoiceId);

    }
}
