using MiniShopMVC.Models.ViewModels;
using MiniShopMVCProject.Models;
using MiniShopMVCProject.Models.Entities;
using MiniShopMVCProject.Models.Filters;

namespace MiniShopMVCProject.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetCategoriesAsync(CategoryFilter filter);
    Task<Category> GetByIdAsync(long id);
    Task<CategoryUpdateViewModel> GetCategoryByIdAsync(long id);
    Task<Category> AddCategoryAsync(CategoryAddViewModel model);
    Task UpdateCategoryAsync(Category model);
    Task DeleteCategoryAsync(int id);
}