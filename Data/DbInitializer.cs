using Assignment1.Data;
using Assignment1.Models;

namespace Assignment1.Data
{
    public class DbInitializer
    {
        // Seeds the database with initial data if it is empty
        public static void Initialize(ApplicationDbContext context)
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
                    Title = "World Cup Third Place",
                    Description = "The third place match of the 2026 FIFA World Cup.",
                    Date = new DateTime(2026, 07, 18),
                    Location = "Miami",
                    BannerUrl = "",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Kylian Mbappe", Email = "inthelife10@gmail.com" },
                        new Attendee { Name = "Jude Bellingham", Email = "haalandbff10@gamil.com" }
                    }
                },
                new Event
                {
                    Title = "World Cup Final",
                    Description = "The final match of the 2026 FIFA World Cup.",
                    Date = new DateTime(2026, 07, 19),
                    Location = "New Jersey",
                    BannerUrl = "",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Lamine Yamal", Email = "lamine19@gmail.com" },
                        new Attendee { Name = "Leo Messi", Email = "messi10@gamil.com" }
                    }
                },
                new Event
                {
                    Title = "Final Exam .NET",
                    Description = "Final Exam for .NET course",
                    Date = new DateTime(2026, 08, 20),
                    Location = "WT119",
                    BannerUrl = "",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Nervous Student", Email = "nervousStu123@yahoo.com" },
                        new Attendee { Name = "Sad Student", Email = "sadStu456@hotmail.com" }
                    }
                },
                new Event
                {
                    Title = "3-Year Anniversary",
                    Description = "lala.",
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
        }
    }
}