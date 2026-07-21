namespace WavePoApiSln.Models.Taisys
{
    public class EsimApiResponse
    {
        public string Status { get; set; } = "";
        public string Message { get; set; } = "";
        public List<string> ResultObj { get; set; } = new List<string>();
    }
}
