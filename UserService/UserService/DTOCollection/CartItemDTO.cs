using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UserService.DTOCollection
{
    /// <summary>
    /// A DTO is simply An Entities Raw Data (Attributes) Without Other Entities Navigation Properties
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
    /// </summary>
    public class CartItemDTO
    {
        public int CartItemID { get; set; }
        public int CartID { get; set; }
        public int ProductID { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public ProductDTO Product { get; set; }

    }
}