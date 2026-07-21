using System.ComponentModel.DataAnnotations;

namespace WavePoApiSln.Data
{
    public class AssetSubType
    {
        [Key]
        public long AssetSubId { get; set; }
        public string AssetSubName { get; set; }
        public string? AssetSubCode { get; set; }
        public int AssetId { get; set; }
    }
}
