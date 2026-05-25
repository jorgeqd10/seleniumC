namespace UiTests.Services.Api.Models.Commands.Inventories
{
    public class InventoryBaseCreateCommand
    {
        public string StateCode { get; set; }
        public string City { get; set; }

        /*
         * Possible values:
         *  TimeZoneId	                            Name	                Abbreviation
            76F99324-016B-4FCF-B787-9EBAC7B4C1F8	Eastern Standard Time	EST
            E588DCCC-DD83-4E6A-B9FB-A409831C38F6	Central Standard Time	CST
            B7243C56-324D-470F-A826-EBF060B61FD1	Mountain Standard Time	MST
            4F776001-7EC6-4C69-8175-D614F0687265	Pacific Standard Time	PST
         */
        public Guid TimeZoneId { get; set; }

        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TicketPrice { get; set; }
        public string TollFreeNumber { get; set; }
        public string Dnis { get; set; }
        public Guid EventFeatureId { get; set; }
        public string EventCode { get; set; }
        public int FiscalYear { get; set; }
        public bool IsLoadTest { get; set; }

        public static InventoryBaseCreateCommand CreateDefault(Guid eventFeatureId = default)
        {
            return new InventoryBaseCreateCommand()
            {
                StateCode = "TN",
                City = "Memphis",
                TimeZoneId = Guid.Parse("E588DCCC-DD83-4E6A-B9FB-A409831C38F6"),
                Name = "Automation Test Event",
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketPrice = 100,
                TollFreeNumber = "1111111111",
                EventFeatureId = (eventFeatureId != default) ? eventFeatureId : Guid.NewGuid(),
                EventCode = "MEMPDH230581",
                FiscalYear = DateTime.UtcNow.Date.Year,
                IsLoadTest = true
            };
        }
    }
}
