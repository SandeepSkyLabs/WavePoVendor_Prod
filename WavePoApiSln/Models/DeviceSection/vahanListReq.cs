namespace WavePoApiSln.Models.DeviceSection
{
    public class vahanListReq
    {
        public int manufacturerId { get; set; }
        public int? distributerId { get; set; }
        public int? delaerId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }  // for keyword search
        public int? MaxDevices { get; set; } = 0;

       
    }
}
