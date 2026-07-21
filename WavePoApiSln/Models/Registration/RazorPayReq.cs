namespace WavePoApiSln.Models.Registration
{
    public class RazorPayReq
    {
        public int EmpId { get; set; }
        public string? razor_pay_code { get; set; } 
        public int razor_pay_by { get; set; }
        public bool razor_pay_status { get; set; } = true;

    }
}
