using Microsoft.AspNetCore.Mvc;
using MiniShopMVC.Models;
using MiniShopMVC.Models.ViewModels;
using MiniShopMVCProject.Models;
using MiniShopMVCProject.Models.Entities;
using MiniShopMVCProject.Models.Filters;
using MiniShopMVCProject.Services.Interfaces;

public class CategoryController(ICategoryService service): Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await service.GetCategoriesAsync(new CategoryFilter());
        return View(ViewBag.Categories);
    }
    
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CategoryAddViewModel model)
    {
        var category = await service.AddCategoryAsync(model);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        
        var category = await service.GetCategoryByIdAsync(id); 
        if (category == null) return NotFound();

        return View(category); 
    }

    [HttpPost]
    public async Task<IActionResult> Update(CategoryUpdateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await service.UpdateCategoryAsync(new Category
        {
            Id = model.Id,
            Name = model.Name
        });

        return RedirectToAction("Index");
    }
    
    [HttpDelete]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await service.DeleteCategoryAsync(id);
        return RedirectToAction("Index");
    }
}