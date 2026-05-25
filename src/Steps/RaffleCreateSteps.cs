using UiTests.Services;
using UiTests.Services.Api.Models.Commands.Inventories;
using UiTests.Services.Api.Raffle;
using Xunit;

namespace UiTests.Steps
{
    public class RaffleCreateSteps : StepsBase
    {
        private readonly InventoriesApi _inventoriesApi;

        public RaffleCreateSteps(InventoriesApi inventoriesApi, IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _inventoriesApi = inventoriesApi;
        }

        #region Given
        #endregion

        #region When

        /// <summary>
        /// Creates a base raffle (without tickets number assigned etc.).
        /// </summary>
        /// <returns>The EventFeatureId of the created base raffle.</returns>
        public Guid WhenCreateBaseRaffle()
        {
            Guid eventFeatureId = Guid.NewGuid();
            Output.WriteLine($"Creating raffle with EventFeatureId: {eventFeatureId}");
            var response = _inventoriesApi.InventoryBaseCreate(InventoryBaseCreateCommand.CreateDefault(eventFeatureId));
            Output.WriteLine($"InventoryBaseCreate API Response: {response.StatusCode}");
            Output.WriteLine($"InventoryBaseCreate Response Content: {response.Content}");
            return eventFeatureId;
        }

        public Guid WhenCreateActiveRaffle()
        {
            Guid eventFeatureId = WhenCreateBaseRaffle();

            var inventoryTicketsUpdateResponse = _inventoriesApi.InventoryTicketsUpdate(eventFeatureId, InventoryTicketsUpdateCommand.CreateDefault());
            Output.WriteLine($"InventoryTicketsUpdate API Response: {inventoryTicketsUpdateResponse.StatusCode}");

            var inventoryTemplatesCreateResponse = _inventoriesApi.InventoryTemplatesCreate(eventFeatureId, InventoryTemplatesCreateCommand.CreateDefault());
            Output.WriteLine($"InventoryTemplatesCreate API Response: {inventoryTemplatesCreateResponse.StatusCode}");

            var inventoryBankInfoUpdateResponse = _inventoriesApi.InventoryBankInfoUpdate(eventFeatureId, InventoryBankInfoUpdateCommand.CreateDefault());
            Output.WriteLine($"InventoryBankInfoUpdate API Response: {inventoryBankInfoUpdateResponse.StatusCode}");

            var inventoryBaseUpdateResponse = _inventoriesApi.InventoryBaseUpdate(eventFeatureId, InventoryBaseUpdateCommand.CreateDefault());
            Output.WriteLine($"InventoryBaseUpdate API Response: {inventoryBaseUpdateResponse.StatusCode}");

            return eventFeatureId;
            //InventoryTicketsUpdate
        }
        #endregion

        #region Then
        #endregion
    }
}
