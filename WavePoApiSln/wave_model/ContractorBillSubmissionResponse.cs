namespace WavePoApiSln.wave_model
{
    public class ContractorBillSubmissionResponse
    {
        public List<ContractorBillSubmissionReportRes>? SkyLabs_Contractor_Bill_Submission_Report_Res { get; set; }
    }

    public class ContractorBillSubmissionReportRes
    {
        public string? Purchase_Order { get; set; }
        public string? RA_Bill_Number { get; set; }
        public string? Unique_Bill_Number { get; set; }
        public string? Contractor_Number { get; set; }
        public string? Contractor_Name { get; set; }
        public string? RA_Bill_Value { get; set; }
        public string? Performa_Invoice_Upload_Date { get; set; }
        public string? PM_SE_Name { get; set; }
        public string? PM_SE_Invoice_Verify_Date { get; set; }
        public string? BE_Name { get; set; }
        public string? BE_Invoice_Verify_Date { get; set; }
        public string? Performa_Invoice_Status { get; set; }
        public string? Final_Invoice_Upload_Date { get; set; }
        public string? Payment_Certificate_Upload_Date { get; set; }
        public string? PO_Line_Item { get; set; }
        public string? SES_Creation_Date { get; set; }
        public string? SES_Value { get; set; }
        public string? Final_SES_Approval_Date { get; set; }
        public string? MIRO_Date { get; set; }
        public string? Payment_Date { get; set; }
        public string? Payment_Amount { get; set; }
        public string? Down_Payment_Request_Amount { get; set; }
        public string? Down_Payment_Request_Date { get; set; }
        public string? Down_Payment_Posting_Date { get; set; }
        public string? Final_Amount { get; set; }     
        public string? Project_Name { get; set; }  
        public string? SES_Number { get; set; }
        public string? MIRO_Number { get; set; } 
        public string? Payment_Doc_No { get; set; }
        public string? Message { get; set; }
    }

    public class ContractorBillRequest
    {
        public string? Purch_doc_from { get; set; }
        public string? Purch_doc_to { get; set; }
        public string? date_from { get; set; }
        public string? date_to { get; set; }
        public string? vendor_No { get; set; }
        public string? apitype { get; set; } = "P";
    }

}
