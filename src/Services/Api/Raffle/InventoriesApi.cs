using RestSharp;
using UiTests.Services.Api.Models.Commands.Inventories;
using UiTests.Services.Api.Models.CustomTypes.Commands.Inventories;

namespace UiTests.Services.Api.Raffle
{
    public class InventoriesApi : ApiBase
    {
        public RestResponse<string> InventoryBaseCreate(InventoryBaseCreateCommand inventoryBaseCreateCommand)
            => Post<string>("Inventories/base", inventoryBaseCreateCommand);

        public RestResponse<string> InventoryTicketsUpdate(Guid eventFeatureId, InventoryTicketsUpdateCommand inventoryTicketsUpdateCommand)
            => Put<string>($"Inventories/{eventFeatureId}/adminInfo/tickets", inventoryTicketsUpdateCommand);

        public RestResponse<string> InventoryBaseUpdate(Guid eventFeatureId, InventoryBaseUpdateCommand inventoryBaseUpdateCommand)
            => Put<string>($"Inventories/{eventFeatureId}/base", inventoryBaseUpdateCommand);

        public RestResponse<string> InventoryTemplatesCreate(Guid eventFeatureId, List<InventoryTemplate> inventoryTemplates)
            => Put<string>($"Inventories/{eventFeatureId}/templates", inventoryTemplates);

        public RestResponse<string> InventoryBankInfoUpdate(Guid eventFeatureId, InventoryBankInfoUpdateCommand inventoryBankInfoUpdateCommand)
            => Put<string>($"Inventories/{eventFeatureId}/bankInfo", inventoryBankInfoUpdateCommand);
    }
}
