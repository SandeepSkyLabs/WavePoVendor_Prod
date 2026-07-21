namespace WavePoApiSln.Models.InventorySection
{
    public class ActivationReportReq
    {
        //public int ReportTypeId { get; set; }
        //public int PageNumber { get; set; } = 1;
        //public int PageSize { get; set; } = 10;
        //public string SearchTerm { get; set; }  // for keyword search
        //public int? MaxDevices { get; set; } = 0;
        //public int userId { get; set; }
        //public string ReportType { get; set; }



        public int userId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SearchTerm { get; set; }
        public int ReportTypeId { get; set; } // 1=All, 2=Used, 3=Unused
        public int? MaxDevices { get; set; }

        // SIM STATUS FILTER
        // 1=Inactive,2=Suspended,3=Terminated,4=Others,5=ExpiredSoon,6=Live,7=Expired
        public int? SimStatusType { get; set; }


        public int? sim_type_id { get; set; } = 0;



    }
}
