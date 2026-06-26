using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

using System;

class Player
{
    public string Name;
    public int Score;
    public bool IsActive;

    public Player(string name)
    {
        Name = name;
        Score = 0;
        IsActive = true;
    }

    public void AddScore(int points)
    {
        Score += points;
    }

    public void Eliminate()
    {
        IsActive = false;
    }

    public void ShowInfo()
    {
        if (IsActive)
        {
            Console.WriteLine(" " + Name + " — Score: " + Score + " 🟢 Active");
        }
        else
        {
            Console.WriteLine(" " + Name + " — Score: " + Score + "  Eliminated");
        }
    }
}