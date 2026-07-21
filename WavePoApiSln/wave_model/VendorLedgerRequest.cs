namespace WavePoApiSln.wave_model
{
    public class VendorLedgerRequest
    {
        public string? Vendor_account_from { get; set; }
        public string? Vendor_account_to { get; set; }
        public string? company_code_from { get; set; }
        public string? company_code_to { get; set; }
        public string? open_a1_key_dt1 { get; set; }
        public string? Clearing_date_from { get; set; }
        public string? Clearing_date_to { get; set; }
        public string? open_at_key_dt2 { get; set; }
        public string? posting_dt_from { get; set; }
        public string? posting_dt_to { get; set; }
        public string? open_item { get; set; }
        public string? cleared_item { get; set; }
        public string? All_item { get; set; }
        public string? Normal_item { get; set; }
        public string? Special_Gl_transaction { get; set; }
        public string? Noted_item { get; set; }
        public string? Customer_item { get; set; }
        public string? Parked_item { get; set; }

        public string? apitype { get; set; } = "P";
    }
}
