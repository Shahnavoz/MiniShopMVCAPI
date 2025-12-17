namespace MiniShopMVCProject.Models.Entities;

public class Order:BaseEntity
{
    public DateTime OrderDate { get; set; }
    public string CustomerName { get; set; }
    public string CustomerPhone { get; set; }
    
    public ICollection<Product> ProductOrders { get; set; } = null;
}