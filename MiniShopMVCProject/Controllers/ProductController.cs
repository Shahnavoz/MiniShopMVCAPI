using Microsoft.AspNetCore.Mvc;
using MiniShopMVCProject.Models.Entities;
using MiniShopMVCProject.Models.Filters;
using MiniShopMVCProject.Models.ViewModels;
using MiniShopMVCProject.Services.Interfaces;

namespace MiniShopMVCProject.Controllers;

public class ProductController(IProductService productService,ICategoryService service):Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Products = await productService.GetProductsAsync(new ProductFilter());
        return View(ViewBag.Products);
    }

    public async Task<IActionResult> Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] ProductAddViewModel model)
    {
        var product = await productService.AddProductAsync(model);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var product = await productService.GetProductByIdAsync(id);
        if(product == null) return NotFound();
        return View(product);
    }

    [HttpPost]

    public async Task<IActionResult> Update([FromForm] ProductUpdateViewModel model)
    {
        if(!ModelState.IsValid)
            return View(model);

        await productService.UpdateProductAsync(new Product
        {
            Id = model.Id,
            Name = model.Name,

        });
        
        return RedirectToAction("Index");
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(int id)
    {
        await productService.DeleteProductAsync(id);
        return RedirectToAction("Index");
    }
    
}