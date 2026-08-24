using System;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace LINQ_Rutland_Xander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Defining game array with games in it.
            Game[] games = new Game[]
            {
                new Game("Minecraft", 'E', "Sandbox"),
                new Game("CS:GO", 'M', "FPS"),
                new Game("Elden Ring", 'M', "Action-Adventure"),
                new Game("Valorant", 'T', "FPS"),
                new Game("Halo 3", 'M', "Action FPS"),
                new Game("ZombCube", 'E', "FPS Survival"),
                new Game("Magnet Destroyer", 'E', "Hyper-Casual"),
                new Game("Paddle Balls", 'E', "Arcade Casual"),
                new Game("Rocket League", 'E', "Action Racing"),
                new Game("Fifa 22", 'E', "Sport")
            };

            // This prints any games' title if it has less than 9 letters in it.
            var shortGames = from game in games
                             where game.Title.Length < 9
                             select $"Game Title: {game.Title.ToUpper()}";

            foreach (var game in games)
            {
                Console.WriteLine(game);
            }

            // This is specifically saying the Title, ESRB Rating, and Genre for one game.
            var mineCraft = games.Where(game => game.Title == "Minecraft")
                            .Select(game => $"Title: {game.Title}, ESRB: {game.Esrb}, Genre: {game.Genre}");

            Console.WriteLine(mineCraft.FirstOrDefault());

            // Finding every game that is rated T for Teen and then writing it to the console.
            var tRated = from game in games
                         where game.Esrb == 'T'
                         select game.Title;

            Console.WriteLine("T Rated Games:");
            foreach( var game in tRated)
            {
                Console.WriteLine(game);
            }

            // Finding every game that is rated E for Everyon and it's an action game before writing it to the console.
            var eRatedAction = from game in games
                               where game.Esrb == 'E' && game.Genre.Contains("Action")
                               select game.Title;

            Console.WriteLine("E Rated Games:");
            foreach (var game in eRatedAction)
            {
                Console.WriteLine(game);
            }

        }
    }
}
