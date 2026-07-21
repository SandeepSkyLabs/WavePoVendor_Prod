using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.DeviceMakeModel
{
    public class DeviceMakeModelMaster_Edit
    {
        [Required]
        public int pk_device_model_id { get; set; }
        [Required]
        public int fk_device_make_id { get; set; }
        [Required]
        public string device_model_name { get; set; }
      
     
        
    }
}
