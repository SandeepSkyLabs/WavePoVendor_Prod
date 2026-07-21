namespace WavePoApiSln.Models.AuthorityPlan
{
	public class AuthorityPlanEditDTO
	{
		public long pk_plan_id { get; set; }
		public int fk_authority_Id { get; set; }
		public string plan_name { get; set; }
		public string plan_description { get; set; }
		public int validity_in_days { get; set; }
		public decimal plan_rate { get; set; }
		
	}
}
