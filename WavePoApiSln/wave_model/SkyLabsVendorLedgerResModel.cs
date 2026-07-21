namespace WavePoApiSln.wave_model
{
    public class SkyLabsVendorLedgerResModel
    {
        public List<SkyLabsVendorLedgerItem> SkyLabs_Vendor_Ledger_Res { get; set; }
    }


    public class SkyLabsVendorLedgerItem
    {
        public string? Assignment { get; set; }
        public string? Document_Number { get; set; }
        public string? Document_Type { get; set; }
        public string? Document_Date { get; set; }
        public string? Amount_in_Local_Currency { get; set; }
        public string? Local_Currency { get; set; }
        public string? Text { get; set; }
        public string? Amount_in_Doc_Curr { get; set; }
        public string? Posting_Date { get; set; }
        public string? Company_Code { get; set; }
        public string? Fiscal_Year { get; set; }
        public string? Account { get; set; }
        public string? Withholding_Tax_Amt { get; set; }
        public string? Invoice_Reference { get; set; }
        public string? GL_Account { get; set; }
        public string? Offsetting_Account { get; set; }
        public string? Extra1 { get; set; }
    }
}
