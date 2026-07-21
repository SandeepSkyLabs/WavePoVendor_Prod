using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Models.DeviceSection
{
    public class DeviceTransferReq
    {
        [Required(ErrorMessage = "Id is required.")]
        public long id { get; set; }

        [Required(ErrorMessage = "Manufacturer ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Manufacturer ID must be greater than 0.")]
        public int fk_manufacturer_id { get; set; }

        [Required(ErrorMessage = "Distributor ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Distributor ID must be greater than 0.")]
        public int fk_distributor_id { get; set; }

        [Required(ErrorMessage = "Dealer ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Dealer ID must be greater than 0.")]
        public int fk_dealer_id { get; set; }

    }
}
