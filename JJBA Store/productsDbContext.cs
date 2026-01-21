using JJBA_Store;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public class productsDbContext : DbContext
{
    public DbSet<Products> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder
    optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(" Data Source=Products.db");
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Category>().HasKey(c => c.categoryID);
        modelBuilder.Entity<Products>().HasKey(p => p.ProductID);
    }
}