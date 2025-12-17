namespace MiniShopMVCProject.Models.Filters;

public class OrderFilter
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public long? Id { get; set; }
    public string? OrderNumber { get; set; }
    public DateTime? OrderDate { get; set; }
}