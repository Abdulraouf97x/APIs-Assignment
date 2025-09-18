// Data/DataContext.cs
using CategoriesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CategoriesApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }
        public DbSet<Category> Categories { get; set; }
    }
}