using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Identity;

namespace Assignment1.Data
{
    public class DbInitializer
    {
        // Seeds the database with initial data if it is empty
        public static async Task Initialize(ApplicationDbContext context, IServiceProvider services)
        {
            // Create the database if it does not exist - hover over the method to read the documentation
            context.Database.EnsureCreated();

            if (context.Events.Any())
            {
                return;   // DB has already been seeded
            }

            var events = new Event[]
            {
                new Event
                {
                    Title = "Final Exam Real-Time",
                    Description = "Final exam for real-time programming course.",
                    Date = new DateTime(2026, 08, 18),
                    Location = "Multiple Rooms - TBD",
                    BannerUrl = "",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Mad Student", Email = "madStu111@hotmail.com" },
                        new Attendee { Name = "Sad Student", Email = "sadStu222@outlook.com" }
                    }
                },
                new Event
                {
                    Title = "Final Exam .NET",
                    Description = "Final exam for .NET course",
                    Date = new DateTime(2026, 08, 20),
                    Location = "WT119",
                    BannerUrl = "",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Nervous Student", Email = "nervousStu123@yahoo.com" },
                        new Attendee { Name = "Excited Student", Email = "excitedStu456@gmail.com" }
                    }
                },
                new Event
                {
                    Title = "Vancouver Trip",
                    Description = "Train ride on Via Rail's \"The Canadian\" from Toronto to Vancouver on a 4 day journey across the country.",
                    Date = new DateTime(2026, 08, 22),
                    Location = "Vancouver, BC",
                    BannerUrl = "https://media.irtsociety.com/wp-content/uploads/2020/04/07120324/canadian-train-moose-lake-cropped.jpg",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Bianca Reaney", Email = "rean0014@algonquinlive.com" },
                        new Attendee { Name = "David Lainez", Email = "lain0053@algonquinlive.com" }
                    }
                },
                new Event
                {
                    Title = "3-Year Anniversary",
                    Description = "lalala, celebration or whatever.",
                    Date = new DateTime(2026, 10, 08),
                    Location = "Wherever",
                    BannerUrl = "",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Bianca Reaney", Email = "rean0014@algonquinlive.com" },
                        new Attendee { Name = "David Lainez", Email = "lain0053@algonquinlive.com" }
                    }
                }
            };

            foreach (Event e in events)
            {
                context.Events.Add(e);
            }

            context.SaveChanges();
            // Seed roles and users
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            // Create roles if they don't exist
            if (!await roleManager.RoleExistsAsync("Organizer"))
                await roleManager.CreateAsync(new IdentityRole("Organizer"));

            if (!await roleManager.RoleExistsAsync("Attendee"))
                await roleManager.CreateAsync(new IdentityRole("Attendee"));

            // Create Organizer user
            if (await userManager.FindByEmailAsync("organizer@eventmanager.com") == null)
            {
                var organizer = new IdentityUser
                {
                    UserName = "organizer@eventmanager.com",
                    Email = "organizer@eventmanager.com"
                };
                await userManager.CreateAsync(organizer, "Organizer@123");
                await userManager.AddToRoleAsync(organizer, "Organizer");
            }

            // Create Attendee user
            if (await userManager.FindByEmailAsync("attendee@eventmanager.com") == null)
            {
                var attendee = new IdentityUser
                {
                    UserName = "attendee@eventmanager.com",
                    Email = "attendee@eventmanager.com"
                };
                await userManager.CreateAsync(attendee, "Attendee@123");
                await userManager.AddToRoleAsync(attendee, "Attendee");
            }
        }
    }
}