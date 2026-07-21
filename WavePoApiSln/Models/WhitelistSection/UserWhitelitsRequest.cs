namespace WavePoApiSln.Models.WhitelistSection
{
    public class UserWhitelitsRequest
    {
        public long userId { get; set; }
        public List<iccidRequest> iccidRequests { get; set; }
    }
    public class iccidRequest
    {
        public string iccid { get; set; }
    }
}
