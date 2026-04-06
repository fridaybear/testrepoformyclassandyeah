using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

Console.WriteLine("Enter Player Name");
string PlayerName = Console.ReadLine();

player Player01 = new player(PlayerName,0,0,0);

Player01.Move();

public class player
{

    List<int> y_explored = new List<int>();
    List<int> x_explored = new List<int>();

    public int xpos;
    public int ypos;

    private string name;
    public int artifacts;


    //constructor
    public player(string name,int artifacts,int ypos,int xpos)
    {
        this.name = name;
        this.artifacts = 0;

        this.ypos = ypos;
        this.xpos = xpos;

    }

    public void Move()
    {
        //ask for input
        Console.WriteLine("Would you like to move up,down,left or right?");
        string ?Movement = Console.ReadLine();

        //valid intput check 
        string[] ValidMovements = {"up","down","left","right"};

        //if not loops until met
        while ( ValidMovements.Contains(Movement.ToLower()) != true)
        {
            Console.WriteLine("Please specify either \"up\",\"down\",\"left\" or \"right\"?");
            Movement = Console.ReadLine();
            
        }
        
        y_explored.Add(ypos);
        x_explored.Add(xpos);

        switch (Movement)
        {
            case ("up"):
            this.ypos += 1;

            Console.WriteLine($"x:{xpos} | y:{ypos}");
            //GENERATE ROOM ...
            break;

            case("down"):
            this.ypos -= 1;

            Console.WriteLine($"x:{xpos} | y:{ypos}");
            //GENERATE ROOM...
            break;

            case("left"):

            this.xpos -= 1;

            Console.WriteLine($"x:{xpos} | y:{ypos}");
            //GENERATE ROOM
            break;

            case("right"):
            this.xpos += 1;

            Console.WriteLine($"x:{xpos} | y:{ypos}");
            //GENERATE ROOM
            break;
        }

        if(x_explored.Contains(xpos) && y_explored.Contains(ypos))
        {
            Console.WriteLine("this area is already explored");
        }

        Console.Write("\n");

        Move();
                
    }

    public void playagain()
    {
        //WOULD LOOP PROGRAM
    }

}