using WavePoApiSln.Data;

namespace WavePoApiSln.Models.Profile
{
	public class ProfileViewDTO
	{

		public int EmpId { get; set; }
		public int RoleId { get; set; }
		public string UserName { get; set; }
		//public string? EmpPassword { get; set; }
		//public string EncPassword { get; set; }
		public string FirstName { get; set; }
		public string? LastName { get; set; }
		public int DeptId { get; set; }
		public string? Contact { get; set; }
		public int ParentId { get; set; }		
		public int EmpStatus { get; set; }
		public string? Email { get; set; }	
		public string? OrgName { get; set; }	
		public string? GSTNo { get; set; }
		public string? PANNo { get; set; }
		public string? Address { get; set; }
		public int? pk_state_id { get; set; }
		public int? pk_city_id { get; set; }
		public string? profile_image_path { get; set; }
		public string? vahan_code1 { get; set; }
		public string? vahan_code2 { get; set; }
		public string? rfc_code { get; set; }
		public string? pk_state_name { get; set; }
		public string? pk_city_name { get; set; }
		public string RoleName { get; set; }
		public bool? Mobile_Verified { get; set; }
		public bool? Email_Verified { get; set; }

		public user_wallets wallets { get; set; }
	}
}
