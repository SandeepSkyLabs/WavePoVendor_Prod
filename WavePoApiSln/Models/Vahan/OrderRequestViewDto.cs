namespace WavePoApiSln.Models.Vahan
{
	public class OrderRequestViewDto
	{

		public long pk_request_id { get; set; }
		public long fk_category_id { get; set; }
		public long fk_subcategory_id { get; set; }
		public int request_qty { get; set; }
		public int created_by { get; set; }
		public int request_status { get; set; }
		public long fk_payment_status_id { get; set; }
		public string InvoiceNo { get; set; }
		public DateTime? RequestDate { get; set; }
		public DateTime? VerifyDate { get; set; }
		public int? VarifyStatusId { get; set; }
		public string DeviceCategoryName { get; set; }
		public string DeviceSubcategoryName { get; set; }
		public string VarifyStatus { get; set; }
		public string PaymentStatus { get; set; }
		public string RequestStatusName { get; set; }
		public string FirstName { get; set; }
		public int IssueQty { get; set; }
	}
}
