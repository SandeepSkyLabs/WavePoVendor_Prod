namespace WavePoApiSln.wave_model
{
    
    public class SkyLabsVendorPoHistoryReportRe 
    {
        public List<SkyLabsVendorPoHistoryItem> SkyLabs_Vendor_Po_history_Report_Res { get; set; }
    }

    public class SkyLabsVendorPoHistoryItem
    {
        public string PR_No { get; set; }
        public string PR_Item { get; set; }
        public string Requisitioner { get; set; }
        public string Company { get; set; }
        public string Plant { get; set; }
        public string Department { get; set; }
        public string PO_No { get; set; }
        public string Item { get; set; }
        public string PO_Date { get; set; }
        public string Doc_Type { get; set; }
        public string Del_Ind { get; set; }
        public string Created_On { get; set; }
        public string Created_By { get; set; }
        public string Vendor { get; set; }
        public string Vendor_Name { get; set; }
        public string Material { get; set; }
        public string Material_Desc { get; set; }
        public string PO_Qty { get; set; }
        public string UOM { get; set; }
        public string Net_Price { get; set; }
        public string Net_Value { get; set; }
        public string Gross_Value { get; set; }
        public string Non_deduct_Tax { get; set; }
        public string Eff_Value { get; set; }
        public string Item_Cat { get; set; }
        public string Acct_Assign { get; set; }
        public string Mat_Doc { get; set; }
        public string GRN_Amount { get; set; }
        public string Mov_Type { get; set; }
        public string Customer { get; set; }
        public string Sales_Ord { get; set; }
        public string SO_Item { get; set; }
        public string Cust_Ref_No { get; set; }
        public string Gate_Entry_No { get; set; }
        public string Gate_Entry_Created_D { get; set; }
        public string Extra1 { get; set; }
        public string Extra2 { get; set; }
        public string Extra3 { get; set; }
        public string Extra4 { get; set; }
        public string Extra5 { get; set; }
    }
}
