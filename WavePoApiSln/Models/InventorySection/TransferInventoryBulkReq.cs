namespace WavePoApiSln.Models.InventorySection
{
    public class TransferInventoryBulkReq
    {
       
        public int? fk_manufacture_id { get; set; }
        public int? fk_distributor_id { get; set; }
        public int? fk_dealer_id { get; set; }
        public List<IccidList> iccidList { get; set; }
    }

    public class IccidList
    {
        public string iccid { get; set; }
        public string? remarks { get; set; }
        public bool? d_status { get; set; } = false;

    }
}
