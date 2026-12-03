using Microsoft.EntityFrameworkCore;
using wt_lab12_12auth_validation_vasileva.Models;

namespace wt_lab12_12auth_validation_vasileva.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Если класс в папке Models называется Student, оставляем так.
    // Если вдруг он называется иначе (например, Person), замени Student на свое имя.
    public DbSet<Student> Students => Set<Student>();
     public DbSet<User> Users => Set<User>(); 
}