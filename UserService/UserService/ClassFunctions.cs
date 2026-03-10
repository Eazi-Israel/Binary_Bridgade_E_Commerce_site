using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Web;
using UserService.DTOCollection;

namespace UserService
{
    public class ClassFunctions
    {
        static DataClasses1DataContext db = new DataClasses1DataContext(
    ConfigurationManager.ConnectionStrings["CampusGearDBConnectionString"].ConnectionString);

        public static ShoppingCart GetCartEntity(int userId)
        {
            return db.ShoppingCarts.FirstOrDefault(c => c.UserID == userId);
        }

        public static List<CartItem> GetCartItemEntities(int cartId)
        {
             return db.CartItems.Where(ci => ci.CartID == cartId).ToList();
        }

        public static InvoiceDTO MapInvoiceDTO(Invoice invoice)
        {
            List<InvoiceItemDTO> invoiceItemDTOs = db.InvoiceItems.Where(ii => ii.InvoiceID == invoice.InvoiceId)
                                                        .Select(ii => new InvoiceItemDTO
                                                        {
                                                            InvItemID = ii.InvItemId,
                                                            InvoiceID = ii.InvoiceID,
                                                            ProductID = ii.ProductID,
                                                            UnitPrice = ii.ProductID,
                                                            Quantity = ii.Quantity
                                                        })
                                                        .ToList();

            InvoiceDTO invoiceDTO = db.Invoices.Where(i => i.UserId == invoice.UserId)
                                        .Select(i => new InvoiceDTO
                                        {
                                            InvoiceID = i.InvoiceId,
                                            UserID = i.UserId,
                                            CheckoutDate = i.CheckOutDate,
                                            InvoiceItems = invoiceItemDTOs
                                        })
                                        .FirstOrDefault();

            return invoiceDTO;
            
        }
    }
}