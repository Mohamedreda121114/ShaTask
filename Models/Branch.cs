using System.ComponentModel.DataAnnotations;

namespace ShaTask.Models
{
    public class Branch
    {
        public int ID { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public int CityID { get; set; }
        public City City { get; set; } = null!;
    }

}
