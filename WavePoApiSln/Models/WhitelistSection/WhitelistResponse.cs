namespace WavePoApiSln.Models.WhitelistSection
{
    public class WhitelistResponse
    {
        public string imei { get; set; }
        public string iccid { get; set; }
        public string? first_sim { get; set; }
        public string? second_sim { get; set; }
        public string? Mob_1 { get; set; }
        public string? Mob_2 { get; set; }
        public string? Mob_3 { get; set; }
        public string? Mob_4 { get; set; }
        public long fk_user_id { get; set; }
        public string? user_name { get; set; }
        public string? org_name { get; set; }
        public string? role_name { get; set; }
        public bool is_valid { get; set; } = false;
        public string? deviceEsn { get; set; }
        public string? deviceMake { get; set; }
        public string? deviceModel { get; set; }
        public string? IP1 { get; set; }
        public string? IP2 { get; set; }
        public string? IP3 { get; set; }
        public string? IP4 { get; set; }      
        public string? Sim_Profile { get; set; }

        public string? PlanName { get; set; }






    }
}
