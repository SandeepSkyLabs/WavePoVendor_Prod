using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WavePoApiSln.Models.SimActivationSection
{
    public class GenerateSimRequestReq
    {
      
        public long? fk_user_id { get; set; }     
        //public long? request_id { get; set; }       
        //public DateTime? request_date { get; set; }       
        public int plan_cat_id { get; set; }    
        public int plan_sub_cat_id { get; set; }       
        //public int? days { get; set; }
        public int months { get; set; }
        //public int? request_status { get; set; }        
        //public int? no_of_sim { get; set; }       
        public decimal request_rate { get; set; }
        public decimal request_amount { get; set; }      
        //public decimal? cgst { get; set; }        
        //public decimal? sgst { get; set; }        
        //public decimal? igst { get; set; }      
        //public decimal? cgst_amt { get; set; }       
        //public decimal? sgst_amt { get; set; }      
        //public decimal? igst_amt { get; set; }      
        //public decimal? total_tax { get; set; }        
        //public decimal? net_amount { get; set; }

        public List<SimRequest> simList { get; set; }
    }

    public class SimRequest
    {
        [Required(ErrorMessage = "action is required")]
        public string action { get; set; }

        [Required(ErrorMessage = "Iccid is required")]
        public string Iccid { get; set; }      
        public string PO_Number { get; set; }        
        public string deviceImei { get; set; }       
        public string deviceEsn { get; set; }    
        public string deviceMake { get; set; }      
        public string deviceModel { get; set; }       
        public string engineNumber { get; set; }             
        public string registrationNumber { get; set; }       
        public string Single_Dual_status { get; set; }

        [Required(ErrorMessage = "PlanName is required")]
        public string PlanName { get; set; }       
        public string Validity { get; set; }      
        public string Project { get; set; }       
        public string RTO_State { get; set; }

        [Required(ErrorMessage = "Device_type is required")]
        public string Device_type { get; set; }        
        public string custodianName { get; set; }    
        public string custodianMobNumber { get; set; }      
        public string poiType { get; set; }    
        public string poiNumber { get; set; }       
        public string poaType { get; set; }     
        public string poaNumber { get; set; }      
        public string AddressProofPath { get; set; }       
        public string IDProofS3Path { get; set; }      
        public string pan_S3_path { get; set; }       
        public string Address { get; set; }       
        public string City { get; set; }       
        public string Pincode { get; set; }

        [Required(ErrorMessage = "IP1 is required")]
        public string IP1 { get; set; }       
        public string IP2 { get; set; }  
        public string IP3 { get; set; }      
        public string IP4 { get; set; }

        [Required(ErrorMessage = "Mob_1 is required")]
        public string Mob_1 { get; set; }       
        public string Mob_2 { get; set; }      
        public string Mob_3 { get; set; }      
        public string Mob_4 { get; set; }

        [Required(ErrorMessage = "Profile is required")]
        public string Profile { get; set; }

        //public long upload_id { get; set; }   

        //public DateTime? created_at { get; set; }
        //public long? request_id { get; set; }
        //public int? plan_cat_id { get; set; }
        //public int? plan_sub_cat_id { get; set; }
        //public int? days { get; set; }
        public int? months { get; set; }
        //public int? request_status { get; set; }
        public int? no_of_sim { get; set; }
        //public decimal? request_rate { get; set; }
        //public decimal? request_amount { get; set; }
        //public decimal? cgst { get; set; }
        //public decimal? sgst { get; set; }
        //public decimal? igst { get; set; }
        //public decimal? cgst_amt { get; set; }
        //public decimal? sgst_amt { get; set; }
        //public decimal? igst_amt { get; set; }
        //public decimal? total_tax { get; set; }
        //public decimal? net_amount { get; set; }

    }
}
