namespace WavePoApiSln.Models.WhitelistSection
{
    public class PostSimWhiteReq
    {
        public long userId { get; set; }
        public List<WhitelistResponse> postData { get; set; }
    }
}
