using MiniShopMVCProject.Models.Entities;
using MiniShopMVCProject.Models.Filters;
using MiniShopMVCProject.Models.ViewModels;

namespace MiniShopMVCProject.Services.Interfaces;

public interface IProductService
{
    List<Product> GetByCategory(int categoryId);
    Task<List<Product>> GetProductsAsync(ProductFilter filter);
    Task<Product> GetProductById(long id);
    Task<ProductUpdateViewModel> GetProductByIdAsync(long Id);
    Task<Product> AddProductAsync(ProductAddViewModel product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(long id);
}