using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MiniShopMVC.Models.ViewModels;
using MiniShopMVCProject.Data;
using MiniShopMVCProject.Models;
using MiniShopMVCProject.Models.Entities;
using MiniShopMVCProject.Models.Filters;
using MiniShopMVCProject.Services.Interfaces;

namespace MiniShopMVCProject.Services;

public class CategoryService(ApplicationDbContext  context,IMapper mapper):ICategoryService
{
    public async Task<List<Category>> GetCategoriesAsync(CategoryFilter filter)
    {
       var query=context.Categories.AsQueryable();
       if(filter.Id!=null) query.Where(x=>x.Id==filter.Id);
       if(!string.IsNullOrEmpty(filter.Name)) query = query.Where(x=>x.Name.Contains(filter.Name));

       return await query.ToListAsync();
    }

    public async Task<Category> AddCategoryAsync(CategoryAddViewModel model)
    {
        var category=mapper.Map<Category>(model);
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        return category;
    }
    public async Task<Category> GetByIdAsync(long id)
    {
        var category = await context.Categories.FindAsync(id);
        if (category == null)
            return null;
        return category;
    }
    public async Task<CategoryUpdateViewModel> GetCategoryByIdAsync(long id)
    {
        var category = await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category == null) return null;

        return new CategoryUpdateViewModel
        {
            Id = category.Id,
            Name = category.Name
        };
    }

    public async Task UpdateCategoryAsync(Category model)
    {
        var category = await context.Categories.FirstOrDefaultAsync(x => x.Id == model.Id);
        if (category == null) return;

        category.Name = model.Name;
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }
    public async Task DeleteCategoryAsync(int id)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(x => x.Id == id);
        
        if (category == null) return;
        
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }

}