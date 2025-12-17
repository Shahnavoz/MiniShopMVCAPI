using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MiniShopMVCProject.Data;
using MiniShopMVCProject.Models.Entities;
using MiniShopMVCProject.Models.Filters;
using MiniShopMVCProject.Models.ViewModels;
using MiniShopMVCProject.Services.Interfaces;

namespace MiniShopMVCProject.Services;

public class ProductService(ApplicationDbContext context,IMapper  mapper):IProductService
{
    public List<Product> GetByCategory(int categoryId)
    {
        return context.Products
            .Include(p => p.Category)
            .Where(p => p.CategoryId == categoryId)
            .ToList();
    }

    public async Task<List<Product>> GetProductsAsync(ProductFilter filter)
    {
        var query = context.Products.AsQueryable();
        if (filter != null) query.Where(x=>x.Id==filter.Id);
        if(!string.IsNullOrWhiteSpace(filter.Name)) 
            query = query.Where(x=>x.Name.Contains(filter.Name));
        if(!string.IsNullOrWhiteSpace(filter.Description))
            query = query.Where(x=>x.Description.Contains(filter.Description));

        return await query.ToListAsync();
    }

    public async Task<Product> GetProductById(long id)
    {
        var product=await context.Products.FindAsync(id);
        if(product==null)
            return null;
        
        return product;
    }

    public async Task<ProductUpdateViewModel> GetProductByIdAsync(long Id)
    {
        var product=await context.Products.FirstOrDefaultAsync(p=>p.Id==Id);
        if(product==null) 
            return null;

        return new ProductUpdateViewModel
        {
            Id = product.Id,
            Name = product.Name,
        };
    }

    public async Task<Product> AddProductAsync(ProductAddViewModel model)
    {
        var product = mapper.Map<Product>(model);
        context.Products.Add(product);
        await context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateProductAsync(Product model)
    {
        var product=await context.Products.FirstOrDefaultAsync(c=>c.Id==model.Id);
        if(product==null) 
            return;
        product.Name = model.Name;
        product.Description = model.Description;
        context.Products.Update(product);
        await context.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(long id)
    {
         var product=await context.Products.FirstOrDefaultAsync(c=>c.Id==id);
        if(product==null) return;
        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }
   
}