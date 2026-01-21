using JJBA_Store;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JJBA_Store
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Trace.Listeners.Clear();
            Trace.Listeners.Add(new TextWriterTraceListener("app.log"));
            Trace.AutoFlush = true;

            SeedDatabase();
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new loginForm());



        }

        static void SeedDatabase()
        {
            using (var db = new usersDbContext())
            {
                db.Database.EnsureCreated();

                if (!db.Users.Any())
                {
                    string adminPassword = "ParolaDeAdmin69";

                    string salt = PasswordHasher.GenerateSalt();
                    string hash = PasswordHasher.HashPassword(adminPassword, salt);

                    db.Users.Add(new Users
                    {
                        Username = "Sfetcu_Eduard911",
                        Email = "sfetcu.eduard-marian.24@stud.umfst.ro",
                        PasswordHash = hash,
                        PasswordSalt = salt,
                        isAdmin = true
                    });
                    db.SaveChanges();
                }
            }

            using (var Productdb = new productsDbContext())
            {
                Productdb.Database.EnsureCreated();

                if (!Productdb.Categories.Any())
                {
                    Productdb.Categories.Add(new Category { Name = "Decorations" });
                    Productdb.Categories.Add(new Category { Name = "Drinkware" });
                    Productdb.Categories.Add(new Category { Name = "Clothing" });
                    Productdb.Categories.Add(new Category { Name = "Jewelry" });

                    Productdb.SaveChanges(); 
                }

                if (!Productdb.Products.Any())
                {
                    Productdb.Products.Add(new Products
                    {
                        Name = "JoJo Poster",
                        Price = "$19.99",
                        Stock = 25,
                        categoryName = "Decorations"

                    });
                    Productdb.Products.Add(new Products
                    {
                        Name = "JoJo Mug",
                        Price = "$12.50",
                        Stock = 0,
                        categoryName = "Drinkware"
                    });
                    Productdb.Products.Add(new Products
                    {
                        Name = "JoJo Figurine",
                        Price = "$37.00",
                        Stock = 3,
                        categoryName = "Decorations"
                    });
                    Productdb.Products.Add(new Products
                    {
                        Name = "JoJo Cup",
                        Price = "$9.65",
                        Stock = 200,
                        categoryName = "Drinkware"

                    });
                    Productdb.Products.Add(new Products
                    {
                        Name = "JoJo Stand Arrow",
                        Price = "$999.99",
                        Stock = 8,
                        categoryName = "Decorations"

                    });
                    Productdb.Products.Add(new Products
                    {
                        Name = "JoJo Ring",
                        Price = "$49.12",
                        Stock = 4,
                        categoryName = "Jewelry"

                    });
                    Productdb.Products.Add(new Products
                    {
                        Name = "JoJo T-shirt",
                        Price = "$79.99",
                        Stock = 87,
                        categoryName = "Clothing"

                    });
                    Productdb.SaveChanges();
                }
            }
        }

    }
}
