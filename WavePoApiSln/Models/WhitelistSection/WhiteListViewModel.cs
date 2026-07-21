namespace WavePoApiSln.Models.WhitelistSection
{
    public class WhiteListViewModel
    {
        public long pk_parent_request_id { get; set; }
        public DateTime request_date { get; set; }
        public int no_of_sim { get; set; } = 0;
        public long created_by { get; set; } = 0;
        public DateTime created_date { get; set; }
        public long updated_by { get; set; }
        public DateTime updated_date { get; set; }
        public long deleted_by { get; set; }
        public DateTime deleted_date { get; set; }
        public bool deleted { get; set; }
        public string created_Name { get; set; }

        public long? fk_customer_id { get; set; } = 0;
        public string? user_name { get; set; }
        public string? org_name { get; set; }
        public string? role_name { get; set; }

        public string request_status { get; set; }

        public string request_no { get; set; }
        public List<ChildData>   childData { get; set; }
    }

    public class ChildData
    {
        public long pk_child_request_id { get; set; }
        public string action_name { get; set; }
        public string Iccid { get; set; }
        public string? PO_Number { get; set; }
        public string deviceImei { get; set; }
        public string deviceEsn { get; set; }
        public string? deviceMake { get; set; }
        public string? deviceModel { get; set; }
        public string? engineNumber { get; set; }
        public string? registrationNumber { get; set; }
        public string? Single_Dual_status { get; set; }
        public string? PlanName { get; set; }
        public string?    Validity { get; set; }
        public string? Project { get; set; }
        public string? RTO_State { get; set; }
        public string?    Device_type { get; set; }
        public string? custodianName { get; set; }
        public string? custodianMobNumber { get; set; }
        public string?    poiType { get; set; }
        public string?    poiNumber { get; set; }
        public string? poaType { get; set; }
        public string? poaNumber { get; set; }
        public string? AddressProofPath { get; set; }
        public string? IDProofS3Path { get; set; }
        public string?    pan_S3_path { get; set; }
        public string? User_Address { get; set; }
        public string? City { get; set; }
        public string? Pincode { get; set; }
        public string? IP1 { get; set; }
        public string? IP2 { get; set; }
        public string? IP3 { get; set; }
        public string? IP4 { get; set; }
        public string? Mob_1 { get; set; }
        public string? Mob_2 { get; set; }
        public string? Mob_3 { get; set; }
        public string? Mob_4 { get; set; }
        public string? Sim_Profile { get; set; }
        public DateTime? created_at { get; set; }
        public long fk_parent_request_id { get; set; }
        public string request_status { get; set; }
        public bool? is_lock { get; set; } = false;
        public string? api_req_status { get; set; }
        public string? api_req_message { get; set; }
        public string? api_req_resultObj { get; set; }
        public string? api_res_status { get; set; }
        public string? api_res_message { get; set; }
        public string? api_res_obj_reason { get; set; }
        public string? api_res_obj_status { get; set; }
        public string? api_res_obj_companyName { get; set; }
        public string? api_res_obj_requestId { get; set; }
        public string? api_res_obj_createdAt { get; set; }
        public string? api_res_obj_statusUpdateTime { get; set; }
        public string? api_res_obj_type { get; set; }


        public long? created_by { get; set; } = 0;
        public DateTime? created_date { get; set; }
        public long? updated_by { get; set; }
        public DateTime? updated_date { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_date { get; set; }
        public bool? deleted { get; set; } = false;
    }
}
