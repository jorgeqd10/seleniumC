using UiTests.Services.Api.Models.CustomTypes.Commands.Inventories;

namespace UiTests.Services.Api.Models.Commands.Inventories
{
    public class InventoryTicketsUpdateCommand
    {
        public int Quantity { get; set; }
        public decimal TicketPrice { get; set; }
        public IEnumerable<InventoryTicketSource> TicketSources { get; set; }

        public static InventoryTicketsUpdateCommand CreateDefault(int quantity = 100, int ticketPrice = 100)
        {
            List<InventoryTicketSourcePaymentOption> paymentOptions = new List<InventoryTicketSourcePaymentOption>
            {
                InventoryTicketSourcePaymentOption.CreditCard,
                InventoryTicketSourcePaymentOption.Cash,
                InventoryTicketSourcePaymentOption.Check,
            };

            return new InventoryTicketsUpdateCommand
            {
                Quantity = quantity,
                TicketPrice = ticketPrice,
                TicketSources = new List<InventoryTicketSource>
                {
                    new InventoryTicketSource { Name = "Open House", PaymentOptions = paymentOptions, },
                    new InventoryTicketSource { Name = "Ticket Outlet", PaymentOptions = paymentOptions, },
                    new InventoryTicketSource { Name = "Mail", PaymentOptions = paymentOptions, },
                    new InventoryTicketSource { Name = "Web", PaymentOptions = paymentOptions, },
                    new InventoryTicketSource { Name = "Phone", PaymentOptions = paymentOptions, },
                    new InventoryTicketSource { Name = "Web Form", PaymentOptions = paymentOptions, },
                    new InventoryTicketSource { Name = "Phone Bank", PaymentOptions = paymentOptions, },
                },
            };
        }
    }
}
