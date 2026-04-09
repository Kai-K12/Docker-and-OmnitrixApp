using Microsoft.AspNetCore.Mvc;
using Ben10OmnitrixApp.Models;

namespace Ben10OmnitrixApp.Controllers
{
    public class OmnitrixController : Controller
    {
        // 1. Simulated Database: A list of our classic aliens
     // 1. Simulated Database: The complete original 10 alien roster
       // 1. Simulated Database: The complete original 10 alien roster with LOCAL images
        private static readonly List<Alien> _alienRoster = new List<Alien>
        {
            new Alien { 
                Id = 1, 
                Name = "Heatblast", 
                Species = "Pyronite", 
                PrimaryPower = "Pyrokinesis (Fire Control)", 
                ImageUrl = "/images/heatblast.png" 
            },
            new Alien { 
                Id = 2, 
                Name = "Wildmutt", 
                Species = "Vulpimancer", 
                PrimaryPower = "Enhanced Senses & Agility", 
                ImageUrl = "/images/wildmutt.jpg" 
            },
            new Alien { 
                Id = 3, 
                Name = "Diamondhead", 
                Species = "Petrosapien", 
                PrimaryPower = "Crystallokinesis", 
                ImageUrl = "/images/Diamond head.jpg" 
            },
            new Alien { 
                Id = 4, 
                Name = "XLR8", 
                Species = "Kineceleran", 
                PrimaryPower = "Super Speed", 
                ImageUrl = "/images/XLR8.jpg" 
            },
            new Alien { 
                Id = 5, 
                Name = "Grey Matter", 
                Species = "Galvan", 
                PrimaryPower = "Super Intelligence", 
                ImageUrl = "/images/Grey Matter.png" 
            },
            new Alien { 
                Id = 6, 
                Name = "Four Arms", 
                Species = "Tetramand", 
                PrimaryPower = "Super Strength", 
                ImageUrl = "/images/Four Arms.jpg" 
            },
            new Alien { 
                Id = 7, 
                Name = "Stinkfly", 
                Species = "Lepidopterran", 
                PrimaryPower = "Flight & Slime Emission", 
                ImageUrl = "/images/Stink Fly.jpg" 
            },
            new Alien { 
                Id = 8, 
                Name = "Ripjaws", 
                Species = "Piscciss Volann", 
                PrimaryPower = "Aquatic Adaptation & Jaw Strength", 
                ImageUrl = "/images/Ripjaws.jpg" 
            },
            new Alien { 
                Id = 9, 
                Name = "Upgrade", 
                Species = "Galvanic Mechamorph", 
                PrimaryPower = "Technopathy & Enhancement", 
                ImageUrl = "/images/Upgrade.jpg" 
            },
            new Alien { 
                Id = 10, 
                Name = "Ghostfreak", 
                Species = "Ectonurite", 
                PrimaryPower = "Intangibility & Invisibility", 
                ImageUrl = "/images/Ghostfreak,png.png" 
            }
        };

        // 2. Action Method: Index
        // This runs when the user goes to /Omnitrix or /Omnitrix/Index
        public IActionResult Index()
        {
            // We pass the list of aliens to the View to be displayed
            return View(_alienRoster);
        }

        // 3. Action Method: Transform
        // This runs when the user clicks a specific alien. E.g., /Omnitrix/Transform/2
        public IActionResult Transform(int id)
        {
            // Find the alien that matches the ID requested
            var selectedAlien = _alienRoster.FirstOrDefault(a => a.Id == id);

            // If the user tries an ID that doesn't exist, handle the error gracefully
            if (selectedAlien == null)
            {
                return NotFound("Alien DNA unreadable. Transformation failed.");
            }

            // Pass the single selected alien to the View
            return View(selectedAlien);
        }
    }
}