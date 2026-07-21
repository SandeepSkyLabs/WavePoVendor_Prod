namespace WavePoApiSln.Models.Support
{
	public class SupportEditDTO
	{
		public int EmpId { get; set; }		
		public string EmployeeName { get; set; }		
		public string? Email { get; set; }
		public string? MobileNo { get; set; }	
		public string? EmpPassword { get; set; }
		public string? Address { get; set; }
		public int? pk_state_id { get; set; }
		public int? pk_city_id { get; set; }
		public string? PinCode { get; set; }
        public int RoleId { get; set; } = 0;
    }
}
