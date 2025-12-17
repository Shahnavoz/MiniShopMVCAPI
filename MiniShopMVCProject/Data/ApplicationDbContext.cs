using Microsoft.EntityFrameworkCore;
using MiniShopMVCProject.Models.Entities;

namespace MiniShopMVCProject.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext>  options):DbContext(options)
{
    public DbSet<Category>  Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<ProductOrder> ProductOrders { get; set; }
    
}