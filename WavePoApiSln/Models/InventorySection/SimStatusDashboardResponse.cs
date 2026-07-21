namespace WavePoApiSln.Models.InventorySection
{
    public class SimStatusDashboardResponse
    {
        public int Inactive { get; set; }
        public int Suspended { get; set; }
        public int Terminated { get; set; }
        public int Others { get; set; }
        public int ExpiredSoon { get; set; }
        public int Live { get; set; }
        public int Expired { get; set; }
        public int Allcount { get; set; }

        public int Optional { get; set; }

        public int LiveOther { get; set; }
    }
}
