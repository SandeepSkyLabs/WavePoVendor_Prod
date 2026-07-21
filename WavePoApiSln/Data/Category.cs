using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WavePoApiSln.Data
{
    [Table("Category")]
    public class CategoryName
    {
        [Key]
        public int CatId { get; set; }
        public string CatName { get; set; }
        public int ParentCatId { get; set; }
        public int CatStatus { get; set; }
        public int DeptId { get; set; }
    }
}
