using AutoMapper;
using MiniShopMVCProject.Models;
using MiniShopMVCProject.Models.Entities;

namespace MiniShopMVCProject.AutoMapper;

public class CategoryMapperProfile:Profile
{
    public CategoryMapperProfile()
    {
        CreateMap<CategoryAddViewModel, Category>();
    }
    
}