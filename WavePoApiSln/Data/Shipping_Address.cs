using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class Shipping_Address
	{
		[Key]
		public long ShipingId { get; set; }
		public int EmpId { get; set; }
		public string OrgName { get; set; }
		public string Address { get; set; }
		public int pk_city_id { get; set; }
		public int pk_state_id { get; set; }
		public string PinCode { get; set; }
		public int IsDeleted { get; set; } = 0;
		public DateTime? created_date { get; set; }
		public DateTime? updated_date { get; set; }
		public DateTime? deleted_date { get; set; }

		public string contact_person_name { get; set; }
		public string contact_person_email { get; set; }
		public string contact_person_mobile { get; set; }

		public bool isDefault { get; set; } = false;
	}
}
