namespace UiTests.Services.Api.Models.Commands.Inventories
{
    public class InventoryBankInfoUpdateCommand
    {
        public string BankName { get; set; }
        public Guid MerchantId { get; set; }

        public static InventoryBankInfoUpdateCommand CreateDefault()
        {
            return new InventoryBankInfoUpdateCommand
            {
                BankName = "test",
                MerchantId = Guid.Parse("6e87c63d-ff6e-4e4a-af61-a574941f5580"),
            };
        }
    }
}
