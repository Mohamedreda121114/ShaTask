using System.ComponentModel.DataAnnotations;

namespace ShaTask.Models
{
    public class Cashier
    {
        public int ID { get; set; }

        [Required]
        [StringLength(200)]
        public string CashierName { get; set; } = string.Empty;

        public int BranchID { get; set; }

        public virtual Branch Branch { get; set; } = null!;
        public virtual ICollection<InvoiceHeader> InvoiceHeaders { get; set; } = new List<InvoiceHeader>();

    }
}
