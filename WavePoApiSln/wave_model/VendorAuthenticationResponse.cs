namespace WavePoApiSln.wave_model
{
    public class VendorAuthenticationResponse
    {
        public List<VendorDetail>? SkyLab_Vendor_Authentication_Res { get; set; }
    }

    public class VendorDetail
    {
        public string? Vendor_Code { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email_id { get; set; }
        public string? status { get; set; }
        public string? message { get; set; }
    }
}
