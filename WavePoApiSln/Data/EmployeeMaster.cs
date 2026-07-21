using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace WavePoApiSln.Data
{
    public class EmployeeMaster
    {
        [Key]
        public int EmpId { get; set; }
        public int RoleId { get; set; }
        public string UserName { get; set; }
        public string? EmpPassword { get; set; }
        public string EncPassword { get; set; }
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public int DeptId { get; set; } = 0;
        public string? Contact { get; set; }
        public int ParentId { get; set; }
        public string? IVRSId { get; set; }
        public int EmpStatus { get; set; }
        public string? Email { get; set; }
        public int LevelId { get; set; }
        public string? DeviceRegistrationId { get; set; }
        public string? IMEINo { get; set; }
        public string? OSType { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? DefaultAccessVehicles { get; set; }
        public DateTime? LoginTime { get; set; }
        public DateTime? LogoutTime { get; set; }
        public string? RFId { get; set; }
        public string? OrgName { get; set; }
        public int? AllowARCode { get; set; }
        public string? GSTNo { get; set; }
        public string? PANNo { get; set; }
        public string? Address { get; set; }

        public int? fk_manufacturer_id { get; set; }
        public int? fk_distributor_Id { get; set; }
        public int? fk_delaer_id { get; set; }
        public int? fk_admin_id { get; set; }

        public int? pk_state_id { get; set; }
        public int? pk_city_id { get; set; }

        public string? profile_image_path { get; set; }

        public string? vahan_code1 { get; set; }
        public string? vahan_code2 { get; set; }
        public string? rfc_code { get; set; }

        public bool Mobile_Verified { get; set; } = false;

        public bool Email_Verified { get; set; } = false;

        public string? PinCode { get; set; }



        public DateTime created_on { get; set; } = DateTime.Now;
        public int created_by { get; set; } = 0;
        public DateTime updated_on { get; set; } = DateTime.Now;
        public int updated_by { get; set; } = 0;
        public DateTime deleted_on { get; set; } = DateTime.Now;
        public int deleted_by { get; set; } = 0;
        public bool is_deleted { get; set; } = false;
        public bool is_active { get; set; } = true;

        public string? razor_pay_code { get; set; } = "";
        public int? razor_pay_by { get; set; } = 0;
        public DateTime? razor_pay_datetime { get; set; } = DateTime.Now;
        public bool? razor_pay_status { get; set; } = true;



        public long? PermissionVersion { get; set; } = 0;
        public DateTime? LastPermissionUpdated { get; set; } = DateTime.Now;

    }
}
