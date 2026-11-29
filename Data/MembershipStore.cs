using wt_lab5_5razor_ostapchuk.Models;

namespace wt_lab5_5razor_ostapchuk.Data;

public static class MembershipStore
{
    public static List<Membership> Memberships { get; } = new()
    {
        new Membership { Id = 1, Name = "Абонемент Годовой", Category = "Абонементы", Price = 500, IsAvailable = true },
        new Membership { Id = 2, Name = "Абонемент Месячный", Category = "Абонементы", Price = 50, IsAvailable = true },
        new Membership { Id = 3, Name = "Персональная тренировка", Category = "Услуги", Price = 80, IsAvailable = false },
        new Membership { Id = 4, Name = "Спортивное питание", Category = "Товары", Price = 30, IsAvailable = true },
        new Membership { Id = 5, Name = "Абонемент на 10 занятий", Category = "Абонементы", Price = 400, IsAvailable = true }
    };
}