namespace UiTests.Services.Api.Models.CustomTypes.Commands.Inventories
{
    public enum InventoryTicketSourcePaymentOption
    {
        CreditCard,
        Cash,
        Check,
    }

    public class InventoryTicketSource
    {
        public string Name { get; set; }
        public List<InventoryTicketSourcePaymentOption> PaymentOptions { get; set; }
    }
}
