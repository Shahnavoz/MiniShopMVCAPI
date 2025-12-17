namespace MiniShopMVCProject.Models.Filters;

public class ProductFilter
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}