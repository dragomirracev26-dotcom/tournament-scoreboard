using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        List<Player> players = new List<Player>();

        Console.WriteLine("Welcome to the Tournament Scoreboard!");

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== TOURNAMENT SCOREBOARD ===");
            Console.WriteLine("1. Add a player");
            Console.WriteLine("2. Show all players");
            Console.WriteLine("3. Add score to a player");
            Console.WriteLine("4. Show only active players");
            Console.WriteLine("5. Eliminate a player");
            Console.WriteLine("6. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter player name: ");
                    string name = Console.ReadLine();

                    Player newPlayer = new Player(name);
                    players.Add(newPlayer);

                    Console.WriteLine(" Player added successfully!");
                    break;

                case "2":
                    if (players.Count == 0)
                    {
                        Console.WriteLine("No players yet. Add one first!");
                    }
                    else
                    {
                        Console.WriteLine("--- PLAYERS ---");

                        for (int i = 0; i < players.Count; i++)
                        {
                            Console.Write((i + 1) + ". ");
                            players[i].ShowInfo();
                        }
                    }
                    break;

                case "3":
                    if (players.Count == 0)
                    {
                        Console.WriteLine("No players yet. Add one first!");
                    }
                    else
                    {
                        Console.Write("Enter the player number: ");
                        int playerNumber = int.Parse(Console.ReadLine());

                        Console.Write("Enter points to add: ");
                        int points = int.Parse(Console.ReadLine());

                        int index = playerNumber - 1;

                        if (index >= 0 && index < players.Count)
                        {
                            players[index].AddScore(points);

                            Console.WriteLine(" Added " + points + " points to " +
                                players[index].Name + "!");

                            players[index].ShowInfo();
                        }
                        else
                        {
                            Console.WriteLine("Invalid player number!");
                        }
                    }
                    break;

                case "4":
                    if (players.Count == 0)
                    {
                        Console.WriteLine("No players yet. Add one first!");
                    }
                    else
                    {
                        bool found = false;

                        Console.WriteLine("--- ACTIVE PLAYERS ---");

                        foreach (Player player in players)
                        {
                            if (player.IsActive)
                            {
                                player.ShowInfo();
                                found = true;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("No active players remaining!");
                        }
                    }
                    break;

                case "5":
                    if (players.Count == 0)
                    {
                        Console.WriteLine("No players yet. Add one first!");
                    }
                    else
                    {
                        Console.Write("Enter the player number to eliminate: ");
                        int playerNumber = int.Parse(Console.ReadLine());

                        int index = playerNumber - 1;

                        if (index >= 0 && index < players.Count)
                        {
                            players[index].Eliminate();
                            Console.WriteLine(players[index].Name + " has been eliminated!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid player number!");
                        }
                    }
                    break;

                case "6":
                    Console.WriteLine("Goodbye!");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option! Try again.");
                    break;
            }
        }
    }
}