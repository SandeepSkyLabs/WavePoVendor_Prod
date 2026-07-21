using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
	public class user_wallets
	{
		[Key]
		public Guid wallet_id { get; set; }= Guid.NewGuid();
		public int employee_id { get; set; }
		public decimal wallet_balance { get; set; } = 0;
		public string wallet_currency { get; set; } = "INR";
		public string wallet_status { get; set; } = "active";
		public DateTime created_at { get; set; } = DateTime.Now;
		public DateTime updated_at { get; set; } = DateTime.Now;
	}
}
