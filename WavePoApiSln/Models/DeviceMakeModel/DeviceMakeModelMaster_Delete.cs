using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.DeviceMakeModel
{
    public class DeviceMakeModelMaster_Delete
    {
        [Required]
        public int pk_device_model_id { get; set; }
    }
}
