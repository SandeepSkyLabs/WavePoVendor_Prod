using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.DeviceMakeMaster
{
    public class DeviceMakeMaster_Edit
    {
        [Required]
        public int pk_device_make_id { get; set; }
        [Required]
        public string device_make_name { get; set; }
   
       
    }
}
