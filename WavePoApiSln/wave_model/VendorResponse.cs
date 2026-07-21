namespace WavePoApiSln.wave_model
{
    public class VendorResponse
    {
        public Vendor? SkyLabs_Vendor_Authentication_Res { get; set; }

        //public List<Vendor>? SkyLabs_Vendor_Authentication_Res { get; set; }


    }

    public class Vendor
    {
        public string? Vendor_Code { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email_id { get; set; }
        public string? Extra1 { get; set; }
        public string? Extra2 { get; set; }
        public string? Extra3 { get; set; }
        public string? Extra4 { get; set; }
        public string? Extra5 { get; set; }
    }
}
