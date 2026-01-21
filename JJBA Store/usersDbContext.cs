using JJBA_Store;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

public class usersDbContext : DbContext
{
    public DbSet<Users> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder
    optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(" Data Source = Users.db");
        }
    }
}

