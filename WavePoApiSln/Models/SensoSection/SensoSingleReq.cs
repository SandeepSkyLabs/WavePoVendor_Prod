namespace WavePoApiSln.Models.SensoSection
{
    public class SensoSingleReq
    {
        public string iccid { get; set; }
    }

    public class SensoBulkReq
    {
        public List<string> iccid { get; set; }
    }
}
