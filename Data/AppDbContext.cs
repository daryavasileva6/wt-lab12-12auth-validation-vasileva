using Microsoft.EntityFrameworkCore;
using wt_lab8_8razor_postgresql_vasileva.Models;

namespace wt_lab8_8razor_postgresql_vasileva.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Если класс в папке Models называется Student, оставляем так.
    // Если вдруг он называется иначе (например, Person), замени Student на свое имя.
    public DbSet<Student> Students => Set<Student>();
}