public class InvoiceDto
{
    public long ID { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public string? CashierName { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public List<InvoiceItemDto> Items { get; set; } = new();
    public double TotalAmount { get; set; }
}
