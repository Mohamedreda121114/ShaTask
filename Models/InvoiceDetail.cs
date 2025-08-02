using ShaTask.Models;

public class InvoiceDetail
{
    public long ID { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public double ItemPrice { get; set; }

    public long InvoiceHeaderID { get; set; }
    public InvoiceHeader InvoiceHeader { get; set; } = null!;
}
