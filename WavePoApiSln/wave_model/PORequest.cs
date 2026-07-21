namespace WavePoApiSln.wave_model
{
    public class PORequest
    {
        public string Vendor_Code { get; set; }
        public DateTime PO_Date_from { get; set; }
        public DateTime Po_Date_to { get; set; }
        public string? apitype { get; set; } = "P";


    }

    public class PODocSupRequest 
    {
        public string? Supplier_from { get; set; }
        public string? Supplier_to { get; set; }
        public string? Purchasing_Organization_from { get; set; }
        public string? Purchasing_Organization_to { get; set; }
        public string? Scope_of_List { get; set; } 
        public string? Selection_Parameters_from { get; set; }
        public string? Selection_Parameters_to { get; set; }
        public string? Document_Type_from { get; set; }
        public string? Document_Type_to { get; set; }
        public string? Purchasing_Group_from { get; set; }
        public string? Purchasing_Group_to { get; set; }
        public string? Plant_from { get; set; }
        public string? Plant_to { get; set; }
        public string? Item_Category_from { get; set; }
        public string? Item_Category_to { get; set; }
        public string? Account_Assignment_Category_from { get; set; }
        public string? Account_Assignment_Category_to { get; set; }
        public string? Delivery_Date_from { get; set; } 
        public string? Delivery_Date_to { get; set; } 
        public string? Validity_Key_Date { get; set; } 
        public string? Range_of_Coverage_to { get; set; }
        public string? Document_Number_from { get; set; }
        public string? Document_Number_to { get; set; }
        public string? Material_from { get; set; }
        public string? Material_to { get; set; }
        public string? Material_Group_from { get; set; }
        public string? Material_Group_to { get; set; }
        //public DateTime? Document_Date_from { get; set; }
        //public DateTime? Document_Date_to { get; set; }
        public string? Document_Date_from { get; set; } 
        public string? Document_Date_to { get; set; } 
        public string? Intern_Article_No_EAN_UPC_from { get; set; }
        public string? Intern_Article_No_EAN_UPC_to { get; set; }
        public string? Suppliers_Material_Number_from { get; set; }
        public string? Suppliers_Material_Number_to { get; set; }
        public string? Supplier_Subrange_from { get; set; }
        public string? Supplier_Subrange_to { get; set; }
        public string? Promotion_from { get; set; }
        public string? Promotion_to { get; set; }
        public string? Season_from { get; set; }
        public string? Season_to { get; set; }
        public string? Season_Year_from { get; set; }
        public string? Season_Year_to { get; set; }
        public string? Short_Text { get; set; }
        public string? Supplier_Name { get; set; }
        public string? apitype { get; set; } = "P";

    }
}
