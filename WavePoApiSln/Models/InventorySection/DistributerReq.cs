namespace WavePoApiSln.Models.InventorySection
{
    public class DistributerReq
    {
        public int ReportTypeId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }  // for keyword search
        public int? MaxDevices { get; set; } = 0;
        public int? manufacturerId { get; set; }
        public int? distributerId { get; set; }
        public int? delaerId { get; set; }
    }
}
