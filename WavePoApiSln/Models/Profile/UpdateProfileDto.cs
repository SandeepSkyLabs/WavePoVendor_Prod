namespace WavePoApiSln.Models.Profile
{
	public class UpdateProfileDto
	{

		public int EmpId { get; set; }

		public string FirstName { get; set; }			
		public string? Contact { get; set; }	
		public string? Email { get; set; }
		public string? OrgName { get; set; }
		public string? GSTNo { get; set; }
		public string? PANNo { get; set; }
		public string? Address { get; set; }
		public int? pk_state_id { get; set; }
		public int? pk_city_id { get; set; }	
		
	
	}
}
