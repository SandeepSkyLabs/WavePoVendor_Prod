using DocumentFormat.OpenXml.Presentation;
using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.SimActivationSection
{
    public class GenerateSimRequestV1Req
    {
        public long? fk_user_id { get; set; }
        public int plan_cat_id { get; set; }
        public int plan_sub_cat_id { get; set; }
        public decimal months { get; set; }
        public decimal request_rate { get; set; }
        public decimal request_amount { get; set; }

        [Required(ErrorMessage = "action is required")]
        public string action { get; set; }

        [Required(ErrorMessage = "Iccid is required")]
        public string Iccid { get; set; }

        public string device_IMEI { get; set; } = "";
        public string? device_ESN { get; set; } = "";
        public string? Device_make { get; set; } = "";
        public string? Device_model { get; set; } = "";
        public string? Single_Dual_status{ get; set; } = "D";
        public string PlanName { get; set; } = "250MB_100SMS";
        public string Project { get; set; } = "AIS140";
        public string? RTO_State { get; set; } = "";
        public string Device_type { get; set; } = "VTS";
        public string? custodianName { get; set; } = "";
        public string? custodianMobNumber { get; set; } = "";
        public string? Address { get; set; } = "";
        public string? City { get; set; } = "";
        public string? PinCode { get; set; } = "";
        public string? IP1 { get; set; } = "0.0.0.0";
        public string? Mob1 { get; set; } = "8791183911";
        public string? Profile { get; set; } = "A+B";

        public int? fk_device_category_id { get; set; } = 0;
        public int? fk_device_subcategory_id { get; set; } = 0;
        public int? fk_integrator_code { get; set; } = 0;
        public int? fk_backend_id { get; set; } = 0;
        public int? fk_sim_profile_id { get; set; } = 0;

    }


   
}
