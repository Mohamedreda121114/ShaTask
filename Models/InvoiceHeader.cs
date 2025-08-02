using ShaTask.Models;
using System.ComponentModel.DataAnnotations;

public class InvoiceHeader
{
    public long ID { get; set; }

    [Required]
    [StringLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; } = DateTime.Now;

    public int? CashierID { get; set; }

    public int BranchID { get; set; }

    public virtual Cashier? Cashier { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();

    // This property is only for in-memory use (NOT mapped to DB)
    public double TotalAmount => InvoiceDetails?.Sum(d => d.ItemCount * d.ItemPrice) ?? 0;
}
