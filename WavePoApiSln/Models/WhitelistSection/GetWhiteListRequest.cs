namespace WavePoApiSln.Models.WhitelistSection
{
    public class GetWhiteListRequest
    {
        public DateTime from_date { get; set; }
        public DateTime to_date { get; set; }
        public long? fk_customer_id { get; set; } = 0;
        public long? parentId { get; set; } = 0;

        // search
        public string? search { get; set; } = "";         // searches request_no, org_name, user_name
        public string? request_status { get; set; } = ""; // filter by parent request_status

        // pagination
        public int page { get; set; } = 1;
        public int pageSize { get; set; } = 20;
    }
}
