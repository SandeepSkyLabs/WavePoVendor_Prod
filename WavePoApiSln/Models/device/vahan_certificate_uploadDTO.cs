namespace WavePoApiSln.Models.device
{
	public class vahan_certificate_uploadDTO
	{
		public long fk_ar_id { get; set; }
		public byte[]? backend_certificate_upload { get; set; }
		public byte[]? vahan_certificate_upload { get; set; }

		public string? backend_certificate { get; set; }
		public string? vahan_certificate { get; set; }
	}
}
