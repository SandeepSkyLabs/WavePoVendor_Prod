namespace WavePoApiSln.Models.ReportSection
{
    public class ActivationRequestModel
    {
        public int user_id { get; set; } = 0;
        public DateTime from_date { get; set; }
        public DateTime to_date { get; set; }
        public string report_filter { get; set; } = "PENDING";
        public int distributer_id { get; set; } = 0;
        public int dealer_id { get; set; } = 0;
        public int? customer_id { get; set; } = 0;

        // Pagination
        public int page_no { get; set; } = 1;
        public int page_size { get; set; } = 50;

        // Search
        public string search_text { get; set; } = "";

    }

    public class ActivationNotificationRequestModel
    {
        public int user_id { get; set; } = 0;        
        public string report_filter { get; set; } = "PENDING";
        public string report_type { get; set; } = "A";// A-Activation, W-White Listing

    }


    public class ActivationRequestModelV2
    {
        public int user_id { get; set; } = 0;
        public DateTime from_date { get; set; }
        public DateTime to_date { get; set; }
        public string report_filter { get; set; } = "PENDING";    
        public int? customer_id { get; set; } = 0;
        // Pagination
        public int page_no { get; set; } = 1;
        public int page_size { get; set; } = 50;
        // Search
        public string search_text { get; set; } = "";

    }
}
