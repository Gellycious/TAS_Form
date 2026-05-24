namespace Vidly.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using Vidly.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<Vidly.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(Vidly.Models.ApplicationDbContext context)
        {
            // 1. Initialize core managers using the live database context
            var userStore = new UserStore<ApplicationUser>(context);
            var userManager = new UserManager<ApplicationUser>(userStore);

            var roleStore = new RoleStore<IdentityRole>(context);
            var roleManager = new RoleManager<IdentityRole>(roleStore);

            // 2. Ensure the management access role exists safely
            if (!roleManager.RoleExists("CanManageMovies"))
            {
                roleManager.Create(new IdentityRole("CanManageMovies"));
            }

            // 3. Look for pre-existing records to avoid primary key conflicts
            var adminUser = userManager.FindByEmail("admin@vidly.com");

            if (adminUser == null)
            {
                // Create a fresh instance if it doesn't exist
                var admin = new ApplicationUser
                {
                    UserName = "admin@vidly.com",
                    Email = "admin@vidly.com"
                };

                // 🟢 FIX: Let ASP.NET dynamically hash "Admin123!" using your app's unique salt rules
                var result = userManager.Create(admin, "Admin123!");

                if (result.Succeeded)
                {
                    userManager.AddToRole(admin.Id, "CanManageMovies");
                }
            }
            else
            {
                // OVERRIDE GUARD: Force-update the password on existing accounts to sync hashes
                userManager.RemovePassword(adminUser.Id);
                userManager.AddPassword(adminUser.Id, "Admin123!");

                // Make sure it's correctly mapped to the administrative role
                if (!userManager.IsInRole(adminUser.Id, "CanManageMovies"))
                {
                    userManager.AddToRole(adminUser.Id, "CanManageMovies");
                }
            }
        }
    }
}