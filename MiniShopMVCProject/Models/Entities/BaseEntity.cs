using System.ComponentModel.DataAnnotations;

namespace MiniShopMVCProject.Models.Entities;

public class BaseEntity
{
    [Key] public long Id { get; set; }
}