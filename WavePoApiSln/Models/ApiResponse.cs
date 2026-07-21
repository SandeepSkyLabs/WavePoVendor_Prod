namespace WavePoApiSln.Models
{
    public class ApiResponse
    {
        public string result { get; set; }
        public string message { get; set; }
        public int status { get; set; }
        public bool isSuccess { get; set; }
        public int totalCount { get; set; }
        public object data { get; set; }

    }
}
