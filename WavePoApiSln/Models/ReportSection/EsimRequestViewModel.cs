namespace WavePoApiSln.Models.ReportSection
{
    public class EsimRequestViewModel
    {
        public int ALL { get; set; }
        public int PENDING { get; set; }
        public int APPROVED { get; set; }
        public int REJECTED { get; set; }

        public List<ActivationList> activationLists { get; set; }
    }


    public class ActivationList()
    {
        public long upload_id { get; set; }
        public string action { get; set; }
        public string Iccid { get; set; }
        public DateTime? created_at { get; set; }
        public Guid? request_id { get; set; }
        public string Validity { get; set; }

        public long? fk_user_id { get; set; }
        public string taisys_resultObj_c { get; set; }
        public string taisys_resultObj_r_status { get; set; }
        public string api_Req_message { get; set; }



        public string category_name { get; set; }
        public string sub_category_name { get; set; }

        public string FirstName { get; set; }
        public string RoleName { get; set; }

        public decimal? request_amount { get; set; } = 0;
        public decimal? total_tax { get; set; } = 0;
        public decimal? net_amount { get; set; } = 0;


        public string manufracture_name { get; set; }
        public string distributer_name { get; set; }
        public string dealer_name { get; set; }

        public string? request_status { get; set; } = "";

        public string? request_no { get; set; } = "";




        public decimal? fk_parent_request_id { get; set; } = 0;
        public decimal? pk_child_request_id { get; set; } = 0;

        public int? customer_id { get; set; } = 0;

        public string? OrgName { get; set; } = "";
        public string? created_by_name { get; set; } = "";

    }
}
