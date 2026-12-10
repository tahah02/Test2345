using ChannelApp.Models;
using System;
using System.Linq;

namespace ChannelApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        { 
            if (!context.Tables.Any(t => t.TableNumber == "SEED-T01"))
            {
                var seedTable = new Table
                {
                    TableNumber = "SEED-T01",
                    QrCodeToken = "seed-qr-token-abc12345",
                    LocationDescription = "Indoor Seeding Booth",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.Tables.Add(seedTable);
            }

            if (!context.MenuItems.Any(m => m.Name == "Seed Espresso"))
            {
                var seedMenu = new MenuItem
                {
                    Name = "Seed Espresso",
                    Description = "Initial seeded dark roast espresso",
                    Price = 3.50m,
                    Category = "Coffee",
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                };
                context.MenuItems.Add(seedMenu);
            }

            context.SaveChanges();
        }
    }
}
