using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Transactions;
using UserService.DTOCollection;

namespace UserService
{
    //
    /// A DTO (Data Transfer Object) is simply An Entities Raw Data (Attributes) Without Other Entities Navigation Properties
    /// It is mostly used For Data Transfer Between Services and Clients
    /// I Used to As I was Encountering A Communication Failure Between The Service And the Client Project
    /// Basically, simply sending The Entities As They Are Over the Service And The Client brings issues such as:
    ///     - Serialization: The Entity Object like Product or User, Are Not Properly Serialized, making it difficult
    ///                     to send information from the Service and Client.
    ///                     Which is the Problem I Was Encountering When Testing the Project.
    ///     - Security: Sending in Entities As They Are From Service To Client and Vice Versa, Can expose the Core Functionality/Data Models of
    ///                 The Service, making it more Vulnerable.
    ///     - ETC.... I think
    ///     
    /// Find out More with the following Links:
    /// https://aspnetboilerplate.com/Pages/Documents/Data-Transfer-Objects
    /// https://medium.com/@mariorodrguezgalicia/what-is-a-dto-in-spring-boot-and-why-should-you-use-it-97651506e516#:~:text=A%20DTO%20is%20simply%20an,the%20application%20to%20other%20layers.
    /// https://www.reddit.com/r/dotnet/comments/gj31lz/why_use_dtos_data_transfer_objects/
    //

    
    public class UserService : IUserService
    {
        DataClasses1DataContext db = new DataClasses1DataContext(
    ConfigurationManager.ConnectionStrings["CampusGearDBConnectionString"].ConnectionString);

        // --------------------------------------------- User Accounts ------------------------------------------------
        /// <summary>
        /// A Function which Registers a User in the Service Database using the parameters below
        /// </summary>
        /// <param name="username"></param>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <param name="userType"></param>
        /// <returns>True after a successful registration; otherwise false</returns>
        public bool isRegistered(string username, string email, string password, string userType)
        {
            try
            {
                User registeredUser = db.Users.FirstOrDefault(u => u.Email.Equals(email));
                if (registeredUser != null)
                    return false;

                var passwordHashed = Secrecy.HashPassword(password);

                User newUser = new User()
                {
                    Username = username,
                    Email = email,
                    Password = passwordHashed,
                    UserType = userType,
                    RegisterDate = DateTime.Now
                };

                db.Users.InsertOnSubmit(newUser);
                db.SubmitChanges();

                return true;
            }
            catch (SystemException es)
            {
                es.ToString();
                return false;
            }
        }
        /// <summary>
        /// A Function that Validates a User's Email and Password that are stored in the Database
        /// if they have already register
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <returns>A UserDTO to the client</returns>
        public UserDTO LogIn(string email, string password)
        {
            var hashed = Secrecy.HashPassword(password);
            // Fetch the entity first
            var userEntity = db.Users.FirstOrDefault(u => u.Email == email && u.Password == hashed);
            if (userEntity == null)
                return null;

            // Update last login time
            userEntity.LastLogin = DateTime.Now;
            db.SubmitChanges();

            // Map to DTO
            UserDTO user = new UserDTO
            {
                UserID = userEntity.UserId,
                Username = userEntity.Username,
                Email = userEntity.Email,
                Password = userEntity.Password,
                RegisterDate = userEntity.RegisterDate,
                UserType = userEntity.UserType,
                LastLogin = userEntity.LastLogin
            };

            return user;
        }


        /// <summary>
        /// A Function that Checks the User ID of a particular user in the Service Database
        /// And If it finds Gives the client the User's information
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>A User DTO (Data Transfer Object) to the client with the User's necessary Information</returns>
        public UserDTO GetUserById(int userId)
        {
            UserDTO user = db.Users.Where(u => u.UserId == userId)
                                .Select(u => new UserDTO 
                                {
                                    UserID = u.UserId,
                                    Username = u.Username,
                                    Email = u.Email,
                                    Password = u.Password,
                                    RegisterDate = u.RegisterDate,
                                    UserType = u.UserType,
                                    LastLogin = u.LastLogin
                                })
                                .FirstOrDefault();
            return user;
        }

        /// <summary>
        /// A Function which Changes the Password a User in the Service Database
        /// It First Checks for the User's ID and Gets the New Password to Replace the Old One
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="newPassword"></param>
        /// <returns>True when A User's Password is Successfully Changed; otherwise False</returns>
        public bool ChangePassword(int userId, string newPassword)
        {
            try
            {
                var passwordHashed = Secrecy.HashPassword(newPassword);
                // Get the actual entity
                var userEntity = (from u in db.Users
                                  where u.UserId.Equals(userId)
                                  select u).FirstOrDefault(); 
                if (userEntity != null)
                {
                    userEntity.Password = passwordHashed;
                    db.SubmitChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// A Function which Deletes a User's Data From the Service Database
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>True if Account Has Successfully Deleted; otherwise false</returns>
        public bool DeleteAccount(int userId)
        {
            var user = db.Users.FirstOrDefault(u => u.UserId == userId);

            if (user != null)
            {
                db.Users.DeleteOnSubmit(user);
                db.SubmitChanges();

                return true;
            }

            return false;
        }

        /// <summary>
        /// A Function which Gets the Number of Registered Customer Users in the Service Database
        /// </summary>
        /// <returns>The Number of Registered Customer Users</returns>
        public int GetRegisteredUsers()
        {
            int nUsers = (from u in db.Users
                              where u.UserType.Equals("customer")
                              select u).Count();

            return nUsers;
        }

        // ---------------------------------- Products --------------------------------------------------------
        /// <summary>
        /// A Function which Returns All the Products (Active or Not) Stored in the Service Database
        /// </summary>
        /// <returns>A List of Product DTOs</returns>
        public List<ProductDTO> GetAllProducts()
        {
           return db.Products
                .Select(p => new ProductDTO { 
                    ProductID = p.ProductId,
                    Name = p.Name,
                    Description = p.Description,
                    ImageURL = p.ImageURL,
                    Category = p.Category,
                    Price = p.Price,
                    Stock = p.Stock,
                    Active = p.Active,
                    IsFeatured = p.IsFeatured,
                    DiscountPercent = p.DiscountPercent,
                    DateAdded = p.DateAdded

                 })
                .ToList();
        }

        /// <summary>
        /// Gets a Particular Product From Their Product ID
        /// </summary>
        /// <param name="productId"></param>
        /// <returns>A Product DTO of A Product from their Product ID</returns>
        public ProductDTO GetProductById(int productId)
        {
            ProductDTO product = db.Products
                .Where(p => p.ProductId == productId)
                .Select(p => new ProductDTO {
                    ProductID = p.ProductId,
                    Name = p.Name,
                    Description = p.Description,
                    ImageURL = p.ImageURL,
                    Category = p.Category,
                    Price = p.Price,
                    Stock = p.Stock,
                    Active = p.Active,
                    IsFeatured = p.IsFeatured,
                    DiscountPercent = p.DiscountPercent,
                    DateAdded = p.DateAdded
                }).FirstOrDefault();
            return product;
        }

        /// <summary>
        /// A Function which Gets the Number of Products Stored in the Service Database
        /// </summary>
        /// <returns>The NUmber of Products in the Service Database</returns>
        public int GetNumProducts()
        {
            return GetAllProducts().Count();
        }

        /// <summary>
        /// Add A New Product Into the Service Database
        /// </summary>
        /// <param name="productDTO"></param>
        /// <returns>True when Product Is Successfully Added; otherwise False</returns>
        public bool AddProduct(ProductDTO productDTO)
        {
            try
            {
                Product product = new Product
                {
                    ProductId = productDTO.ProductID,
                    Name = productDTO.Name,
                    Description = productDTO.Description,
                    ImageURL = productDTO.ImageURL,
                    Category = productDTO.Category,
                    Price = productDTO.Price,
                    Stock = productDTO.Stock,
                    Active = true,
                    IsFeatured = productDTO.IsFeatured,
                    DiscountPercent = productDTO.DiscountPercent,
                    DateAdded = productDTO.DateAdded
                };
                db.Products.InsertOnSubmit(product);
                db.SubmitChanges();

                return true;
            }
            catch
            {
                return false;
            }
            
        }

        /// <summary>
        /// Updates a Product's Information in the Service Database
        /// </summary>
        /// <param name="updatedProduct"></param>
        /// <returns>True when Product Is Updated Successfully; otherwise false</returns>
        public bool UpdateProduct(ProductDTO updatedProduct)
        {
            try
            {
                var currentProduct = db.Products.FirstOrDefault(p => p.ProductId == updatedProduct.ProductID);

                if (currentProduct != null)
                {
                    currentProduct.Name = updatedProduct.Name;
                    currentProduct.Price = updatedProduct.Price;
                    currentProduct.Description = updatedProduct.Description;
                    currentProduct.Category = updatedProduct.Category;
                    currentProduct.ImageURL = updatedProduct.ImageURL;
                    currentProduct.Stock = updatedProduct.Stock;
                    currentProduct.IsFeatured = updatedProduct.IsFeatured;
                    currentProduct.DiscountPercent = updatedProduct.DiscountPercent;

                    db.SubmitChanges();
                }

                return true;
            
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Simply "Deletes" a Product By Deactivating It
        /// </summary>
        /// <param name="productId"></param>
        /// <returns>True when Product is Successfully Deleted; otherwise false</returns>
        public bool DeleteProduct(int productId)
        {
            try
            {
                var productEntity = (from p in db.Products
                                     where p.ProductId.Equals(productId)
                                     select p).FirstOrDefault();
                if (productEntity != null)
                {
                    productEntity.Active = !productEntity.Active;
                    db.SubmitChanges();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        //------------------------------------------- Cart ---------------------------------------------------

        /// <summary>
        /// Creates a Cart in the Service Database and Returns back Information of the Cart After Insertion
        /// </summary>
        /// <param name="cartDTO"></param>
        /// <returns>A Shopping Cart's DTO</returns>
        public ShoppingCartDTO initializeCart(ShoppingCartDTO cartDTO)
        {
            ShoppingCart cart = new ShoppingCart
            {
                UserID = cartDTO.UserID,
                CartToken = cartDTO.CartToken,
                DateCreated = cartDTO.DateCreated,
                LastUpdated = cartDTO.LastUpdated
            };

            db.ShoppingCarts.InsertOnSubmit(cart);
            db.SubmitChanges();

            cartDTO.CartID = cart.CartId;

            return cartDTO;
        }

        /// <summary>
        /// Uses A Unique Cart Token To Get a Particular Shopping Cart
        /// </summary>
        /// <param name="cartToken"></param>
        /// <returns>The Shopping Cart's Gotten From the Cart Token</returns>
        public ShoppingCartDTO GetCartByToken(string cartToken)
        {
            ShoppingCartDTO cart = db.ShoppingCarts
                .Where(c => c.CartToken.ToString() == cartToken)
                .Select(c => new ShoppingCartDTO 
                        { 
                            CartID = c.CartId,
                            UserID = c.UserID,
                            CartToken = c.CartToken,
                            DateCreated = c.DateCreated,
                            LastUpdated = c.LastUpdated
                        }).FirstOrDefault();
            return cart;
        }

        /// <summary>
        /// Uses a Cart ID to Get A Particular Shopping Cart
        /// </summary>
        /// <param name="cartId"></param>
        /// <returns>The Shopping Cart DTO</returns>
        public ShoppingCartDTO GetCartById(int cartId)
        {
            ShoppingCartDTO cart = db.ShoppingCarts
                .Where(c => c.CartId == cartId)
                .Select(c => new ShoppingCartDTO
                {
                    CartID = c.CartId,
                    UserID = c.UserID,
                    CartToken = c.CartToken,
                    DateCreated = c.DateCreated,
                    LastUpdated = c.LastUpdated
                }).FirstOrDefault();
            return cart;
        }

        /// <summary>
        /// Uses A User ID to Get A Particular Shopping Cart
        /// </summary>
        /// <param name="cartId"></param>
        /// <returns>The Shopping Cart DTO</returns>
        public ShoppingCartDTO GetCartByUserId(int userId)
        {
            ShoppingCartDTO cart = db.ShoppingCarts
                .Where(c => c.UserID == userId)
                .Select(c => new ShoppingCartDTO
                {
                    CartID = c.CartId,
                    UserID = c.UserID,
                    CartToken = c.CartToken,
                    DateCreated = c.DateCreated,
                    LastUpdated = c.LastUpdated
                }).FirstOrDefault();
            return cart;
        }

        /// <summary>
        /// Checks If User Has A Cart Assigned To Them
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>True If User Does Indeed Have A Cart Already; otherwise False</returns>
        public bool UserHasCart(int userId)
        {
            return db.ShoppingCarts.Any(c => c.UserID == userId);
        }

        /// <summary>
        /// For Convenience To Reassign A Cart to A User After User Logins Or Stuff
        /// </summary>
        /// <param name="cartId"></param>
        /// <param name="userId"></param>
        /// <returns>True when A Cart Is Successfully Updated; otherwise False</returns>
        public bool UpdateCart(int cartId, int userId)
        {
            try
            {
                ShoppingCart cart = db.ShoppingCarts.FirstOrDefault(c => c.CartId == cartId);

                if (cart != null)
                {
                    cart.UserID = userId;
                    db.SubmitChanges();
                }

                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// A Function which Gets All The Items Stored in A Shopping Cart
        /// </summary>
        /// <param name="cartId"></param>
        /// <returns>A List of Items Fromt the Cart</returns>
        public List<CartItemDTO> GetCartItems(int cartId)
        {
            var cartItems = db.CartItems.Where(ci => ci.CartID == cartId)
                                        .Select(ci => new CartItemDTO
                                        {
                                            CartItemID = ci.CartItemId,
                                            CartID = ci.CartID,
                                            ProductID = ci.ProductID,
                                            Quantity = ci.Quantity,
                                            Product = GetProductById(ci.ProductID)
                                        })
                                        .ToList();
            return cartItems;
        }

        /// <summary>
        /// Add A Product Item To A User's Cart
        /// </summary>
        /// <param name="cartItem"></param>
        /// <returns>True when An Item is Successfully Added To A Cart; otherwise False</returns>
        public bool AddToCart(CartItemDTO cartItem)
        {
            try
            {
                CartItem existingItem = db.CartItems.SingleOrDefault(ci => ci.CartID == cartItem.CartID && ci.ProductID == cartItem.ProductID);

                if (existingItem != null)
                {
                    existingItem.Quantity += cartItem.Quantity;
                }
                else
                {
                    // Applys Discount When Added To Cart
                    ProductDTO product = GetProductById(cartItem.ProductID);
                    decimal FinalPrice = product.Price;

                    CartItem newCartItem = new CartItem
                    {
                        CartID = cartItem.CartID,
                        ProductID = cartItem.ProductID,
                        UnitPrice = FinalPrice,
                        Quantity = cartItem.Quantity
                    };
                    db.CartItems.InsertOnSubmit(newCartItem);
                }

                db.SubmitChanges();

                return true;

            }
            catch
            {
                return false;
            }
            
        }

        /// <summary>
        /// Adds A Product Item to A Specified Cart Using the Cart ID
        /// </summary>
        /// <param name="cartId"></param>
        /// <param name="cartItem"></param>
        /// <returns>True When A Cart Item Is Successfully Added To New Cart</returns>
        public bool AddToCart(int cartId, CartItemDTO cartItem)
        {
            try
            {
                CartItem existingItem = db.CartItems.SingleOrDefault(ci => ci.CartID == cartId && ci.ProductID == cartItem.ProductID);

                if (existingItem != null)
                {
                    existingItem.Quantity += cartItem.Quantity;
                }
                else
                {
                    // Applys Discount When Added To Cart
                    ProductDTO product = GetProductById(cartItem.ProductID);
                    decimal FinalPrice = product.Price;
                    
                    CartItem newCartItem = new CartItem
                    {
                        CartID = cartId,
                        ProductID = cartItem.ProductID,
                        UnitPrice = FinalPrice,
                        Quantity = cartItem.Quantity
                    };
                    db.CartItems.InsertOnSubmit(newCartItem);
                }

                db.SubmitChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks If A Product Item is Already in a User's Shopping Cart
        /// </summary>
        /// <param name="cartId"></param>
        /// <param name="productId"></param>
        /// <returns>True If A Cart Item Is Already In A Cart</returns>
        public bool AlreadyInCart(int cartId, int productId)
        {
            return db.CartItems.Any(ci => ci.CartID == cartId && ci.ProductID == productId);
        }

        /// <summary>
        /// Merges Two Carts With Their Items Into One Cart
        /// </summary>
        /// <param name="previousCartId"></param>
        /// <param name="newCartId"></param>
        /// <returns>True when Carts Have Successfully Merge; otherwise False</returns>
        public bool MergeCarts(int previousCartId, int newCartId)
        {
            try 
            {
                var Items = db.CartItems.Where(ci => ci.CartID == previousCartId).ToList();

                foreach (CartItem item in Items)
                {
                    CartItem existingItem = db.CartItems.FirstOrDefault(ci => ci.CartID == newCartId && ci.ProductID == item.ProductID);

                    if (existingItem != null)
                    {
                        // Increase Quantity if Item Exist In Cart
                        existingItem.Quantity += item.Quantity;

                        // Deletes Items From Old Cart
                        db.CartItems.DeleteOnSubmit(item);
                    }
                    else
                    {
                        // Item Does Not Already Exist In Cart
                        item.CartID = newCartId;
                    }
                }

                // Deletes The Old Cart, to Avoid User having More Than One Cart
                ShoppingCart oldCart = db.ShoppingCarts.Single(c => c.CartId == previousCartId);
                db.ShoppingCarts.DeleteOnSubmit(oldCart);

                db.SubmitChanges();

                return true;
            } 
            catch
            {
                return false;
            }
            
        }

       /// <summary>
       /// A Function which Deletes A Cart Item From a Cart
       /// </summary>
       /// <param name="cartItemId"></param>
       /// <returns>True when Cart Item is Successfully Deleted From Cart</returns>
        public bool RemoveCartItem(int cartItemId)
        {
            try
            {
                CartItem cartItem = db.CartItems.FirstOrDefault(ci => ci.CartItemId == cartItemId);

                if (cartItem != null)
                {
                    db.CartItems.DeleteOnSubmit(cartItem);
                    db.SubmitChanges();
                }

                return true;
            }
            catch
            {
                return false;
            }
            
        }

        //-------------------------------- Invoice & Invoice Item -------------------------------------------------
        /// <summary>
        /// A Function which Generates Invoice Information After a User Has Finalised Their Purchase
        /// The Invoice is Generated From the Shopping Cart and All the Product Items Bought
        /// Basically it creates and stores an Invoice in the Service Database
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>An Invoice DTO</returns>
        public InvoiceDTO CreateInvoice(int userId)
        {
            ShoppingCart cart = ClassFunctions.GetCartEntity(userId);

            if (cart != null)
            {
                // Gets Cart Item Entities
                List<CartItem> cartItems = ClassFunctions.GetCartItemEntities(cart.CartId);
                if (cartItems.Count <= 0)
                    return null;

                Invoice invoice = new Invoice
                {
                    UserId = userId,
                    CheckOutDate = DateTime.Now,
                };

                // Makes Sure That the Invoice Is Successful Stored in the Database To Proceed With the Rest of the Instructions
                // Aborts the entire Transaction If the Invoice is Not Stored Successfull Or if anything else goes wrong
                using (var transaction = new TransactionScope())
                {
                    db.Invoices.InsertOnSubmit(invoice);
                    db.SubmitChanges();

                    foreach (CartItem item in cartItems)
                    {
                        InvoiceItem invoiceItem = new InvoiceItem
                        {
                            InvoiceID = invoice.InvoiceId,
                            ProductID = item.ProductID,
                            UnitPrice = item.UnitPrice,
                            Quantity = item.Quantity
                        };

                        db.InvoiceItems.InsertOnSubmit(invoiceItem);
                    }

                    db.CartItems.DeleteAllOnSubmit(cartItems);
                    db.SubmitChanges();

                    transaction.Complete();
                }

                // Maps the Invoice Information From the Invoice Entity to an Invoice DTO
                return ClassFunctions.MapInvoiceDTO(invoice); 
            }
            return null;            
        }

        public List<UserDTO> GetAllUsers()
        {
            try
            {
                return db.Users.Select(u => new UserDTO
                {
                    UserID = u.UserId,
                    Username = u.Username,
                    Email = u.Email,
                    Password = u.Password,
                    RegisterDate = u.RegisterDate,
                    UserType = u.UserType,
                    LastLogin = u.LastLogin
                }).ToList();
            }
            catch
            {
                return new List<UserDTO>();
            }
        }

        public bool UpdateUser(UserDTO user)
        {
            try
            {
                var existing = db.Users.FirstOrDefault(u => u.UserId == user.UserID);
                if (existing != null)
                {
                    existing.Username = user.Username;
                    existing.Email = user.Email;
                    existing.UserType = user.UserType;
                    // Only update password if provided
                    if (!string.IsNullOrEmpty(user.Password))
                        existing.Password = Secrecy.HashPassword(user.Password);

                    db.SubmitChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public List<InvoiceDTO> GetInvoicesByUserId(int userId)
        {
            try
            {
                return db.Invoices
                    .Where(i => i.UserId == userId)
                    .Select(i => new InvoiceDTO
                    {
                        InvoiceID = i.InvoiceId,
                        UserID = i.UserId,
                        CheckoutDate = i.CheckOutDate,
                        TotalAmount = i.TotalAmount,
                        InvoiceItems = i.InvoiceItems.Select(ii => new InvoiceItemDTO
                        {
                            InvItemID = ii.InvItemId,
                            InvoiceID = ii.InvoiceID,
                            ProductID = ii.ProductID,
                            Quantity = ii.Quantity,
                            UnitPrice = ii.UnitPrice
                        }).ToList()
                    }).ToList();
            }
            catch
            {
                return new List<InvoiceDTO>();
            }
        }

        public InvoiceDTO GetInvoiceById(int invoiceId)
        {
            try
            {
                var i = db.Invoices.FirstOrDefault(x => x.InvoiceId == invoiceId);
                if (i == null) return null;

                return new InvoiceDTO
                {
                    InvoiceID = i.InvoiceId,
                    UserID = i.UserId,
                    CheckoutDate = i.CheckOutDate,
                    TotalAmount = i.TotalAmount,
                    InvoiceItems = i.InvoiceItems.Select(ii => new InvoiceItemDTO
                    {
                        InvItemID = ii.InvItemId,
                        InvoiceID = ii.InvoiceID,
                        ProductID = ii.ProductID,
                        Quantity = ii.Quantity,
                        UnitPrice = ii.UnitPrice
                    }).ToList()
                };
            }
            catch
            {
                return null;
            }
        }

    }
}
