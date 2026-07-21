namespace WavePoApiSln.Models.Profile
{
	public class UpdatePasswordReqDTO
	{
		public int EmpId { get; set; }
		public string OldPassword { get; set; }
		public string NewPassword { get; set; }
		public string RePassword { get; set; }
	}
}
