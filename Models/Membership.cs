using System.ComponentModel.DataAnnotations;

namespace wt_lab5_5razor_ostapchuk.Models;

public class Membership
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите категорию")]
    public string Category { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "Цена должна быть больше 0")]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }
}