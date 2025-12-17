namespace MiniShopMVCProject.Models.Filters;

public class CategoryFilter
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public long Id { get; set; }
    public string Name { get; set; }
}