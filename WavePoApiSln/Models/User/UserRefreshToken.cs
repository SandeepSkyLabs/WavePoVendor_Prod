namespace WavePoApiSln.Models.User
{
    public class UserRefreshToken
    {
        public int Id { get; set; }
        public int EmpId { get; set; }
        public string RefreshToken { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
