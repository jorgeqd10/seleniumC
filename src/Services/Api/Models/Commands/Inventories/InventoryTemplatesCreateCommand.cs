using UiTests.Services.Api.Models.CustomTypes.Commands.Inventories;

namespace UiTests.Services.Api.Models.Commands.Inventories
{
    public class InventoryTemplatesCreateCommand
    {
        public static List<InventoryTemplate> CreateDefault()
        {
            return new List<InventoryTemplate>()
            {
                new InventoryTemplate()
                {
                    Name = "Ticket Template",
                    Type = "Ticket Template",
                    TemplateBase64 = File.ReadAllText("Base64TicketTemplate.txt"),
                },
                new InventoryTemplate()
                {
                    Name = "Email Template",
                    Type = "Email Template",
                    TemplateBase64 = File.ReadAllText("Base64EmailTemplate.txt"),
                },
            };
        }
    }
}
