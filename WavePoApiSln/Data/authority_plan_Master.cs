using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class authority_plan_Master
	{
		[Key]
		public long pk_plan_id { get; set; }
		public int fk_authority_Id { get; set; }
		public string plan_name { get; set; }
		public string plan_description { get; set; }
		public int validity_in_days { get; set; }
		public decimal plan_rate { get; set; }
		public DateTime? CreatedDate { get; set; }
		public string? CreatedBy { get; set; }
		public DateTime? UpdatedDate { get; set; }
		public string? UpdatedBy { get; set; }
		public int IsDeleted { get; set; }
		public int IsActive { get; set; }
	}
}
