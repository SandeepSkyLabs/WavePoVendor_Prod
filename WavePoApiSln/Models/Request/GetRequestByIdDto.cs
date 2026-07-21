namespace WavePoApiSln.Models.Request
{
	public class GetRequestByIdDto
	{
		public long pk_request_id { get; set; }
		public int created_by { get; set; }

		public int isService { get; set; } 

	}
}
