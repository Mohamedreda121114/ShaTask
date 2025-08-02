using System.ComponentModel.DataAnnotations;

namespace ShaTask.Models
{
    public class City
    {
        public int ID { get; set; }
        
        [Required]
        [StringLength(200)]
        public string CityName { get; set; } = string.Empty;
        
        public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();
    }
}
