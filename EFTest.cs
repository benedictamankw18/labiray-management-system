using System;
using System.Data.Entity;
using Owen.Models;

namespace EFTest
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Testing Entity Framework setup...");

                // Test database context creation
                using (var context = new LMSDbContext())
                {
                    Console.WriteLine("Database context created successfully!");

                    // Test if we can access the DbSets
                    var users = context.Users;
                    var roles = context.Roles;
                    var courses = context.Courses;

                    Console.WriteLine("All DbSets are accessible!");
                    Console.WriteLine("Entity Framework validation passed!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Error: {ex.InnerException.Message}");
                }
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}