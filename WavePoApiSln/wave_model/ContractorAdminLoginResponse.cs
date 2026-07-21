namespace WavePoApiSln.wave_model
{
    public class ContractorAdminLoginResponse
    {
        public ContractorAdminLogin? SkyLabs_Contractor_Admin_Login_Res { get; set; }
    }

    public class ContractorAdminLogin
    {
        public string? emp_id { get; set; }
        public string? emp_name { get; set; }
        public string? phone_no { get; set; }
        public string? mai_id { get; set; }
        public string? Message { get; set; }
    }
}