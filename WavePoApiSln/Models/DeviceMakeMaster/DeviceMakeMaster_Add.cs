using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.DeviceMakeMaster
{
    public class DeviceMakeMaster_Add
    {
        [Required]
        public string device_make_name { get; set; }
       
    }
}
