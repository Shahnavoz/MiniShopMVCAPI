using AutoMapper;
using MiniShopMVCProject.Models.Entities;
using MiniShopMVCProject.Models.ViewModels;

namespace MiniShopMVCProject.AutoMapper;

public class ProductMapperProfile:Profile
{
    public ProductMapperProfile()
    {
        CreateMap<ProductAddViewModel, Product>();
    }
    
}