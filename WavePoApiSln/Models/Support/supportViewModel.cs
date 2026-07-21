namespace WavePoApiSln.Models.Support
{
    public class supportViewModel
    {
        public int user_id { get; set; }
        public string user_name { get; set; }
        public string org_name { get; set; } = string.Empty;
        public string user_email { get; set; }
        public string user_contact { get; set; }
        public int role_id { get; set; }
        public string role_name { get; set; }

        public string? Address { get; set; }
        public int? pk_state_id { get; set; }
        public int? pk_city_id { get; set; }    

        public string? PinCode { get; set; }

        public string? EmpPassword { get; set; }


    }
}
