namespace WavePoApiSln.Models.Profile
{
	public class UpdateProfileImageReqDto
	{
		public int EmpId { get; set; }
		public byte[]? ImagePath { get; set; }

		public string? ImageName { get; set; }
	}
}
