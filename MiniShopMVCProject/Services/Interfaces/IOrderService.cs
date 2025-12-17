using MiniShopMVCProject.Models.Entities;
using MiniShopMVCProject.Models.Filters;

namespace MiniShopMVCProject.Services.Interfaces;

public interface IOrderService
{
    Task<List<Order>> GetOrdersAsync(OrderFilter filter);
    Task<Order> GetOrderAsync(long id);
    
}