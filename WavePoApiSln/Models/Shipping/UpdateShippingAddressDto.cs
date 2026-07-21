namespace WavePoApiSln.Models.Shipping
{
	public class UpdateShippingAddressDto
	{
		public long ShipingId { get; set; }
		public int EmpId { get; set; }
		public string OrgName { get; set; }
		public string Address { get; set; }
		public int pk_city_id { get; set; }
		public int pk_state_id { get; set; }
		public string PinCode { get; set; }

		public string contact_person_name { get; set; }
		public string contact_person_email { get; set; }
		public string contact_person_mobile { get; set; }

		public bool isDefault { get; set; }

	}
}
