using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class Context : DbContext
    {
        public Context(DbContextOptions dbContextOptions) : base(dbContextOptions) { }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Department> Departments { get; set; }
    }

    /** 
     * метода OnConfiguring здесь нет, поскольку в контексте современных бд
     * более правильно будет инициировать подключение в
     * Program.cs в билдере, так как конфигурация хранится в appsettings.json, 
     * что будет более консистентно
    */
}
