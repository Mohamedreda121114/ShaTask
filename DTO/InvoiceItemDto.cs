public class InvoiceItemDto
{
    public string ItemName { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public double ItemPrice { get; set; }
    public double Total => ItemCount * ItemPrice;
}
