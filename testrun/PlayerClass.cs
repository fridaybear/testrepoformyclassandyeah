using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace game.stuff;

public static class utilites {
    public static string startScript()
    {
        Console.WriteLine("please enter your username");
        Console.WriteLine("username must be between 3 and 20 characters long: ");
        string PlayerName = Console.ReadLine();

        Console.Write("\n");

        if(PlayerName == "" || PlayerName.Length < 3 || PlayerName.Length > 20)
        {
            startScript();
        }

        return PlayerName;


    }
}
public class player
{

    HashSet<(int X, int y)> explored = new HashSet<(int, int)>();
    

    public int xpos;
    public int ypos;

    private string name;
    public int artifacts = 0;


    //constructor
    public player(string name,int artifacts,int ypos,int xpos)
    {
        this.name = name;
        this.artifacts = artifacts;

        this.ypos = ypos;
        this.xpos = xpos;
    }


    public void Move()
    {
        Console.WriteLine("\nWould you like to move up,down,left or right?");
        string ?Movement = Console.ReadLine();

        //valid intput check 
        string[] ValidMovements = {"up","down","left","right"};

        //if not loops until met
        while ( ValidMovements.Contains(Movement.ToLower()) != true)
        {
            Console.Clear();
            Console.WriteLine("\n\nPlease specify either \"up\",\"down\",\"left\" or \"right\"?");
            Movement = Console.ReadLine();
            
        }
        
        explored.Add((xpos, ypos));
        enemyRoom newRoom = new enemyRoom("scary room",false,0,0);

        switch (Movement)
        {
            case ("up"):
            this.ypos += 1;
        
            
            break;

            case("down"):
            this.ypos -= 1;
            
            break;

            case("left"):

            this.xpos -= 1;
            
            break;

            case("right"):
            this.xpos += 1;
            

            break;
        }
        
    


    if(explored.Contains((xpos,ypos)))
        {
            Console.Clear();
            Console.WriteLine("this area is already explored");
            Console.WriteLine($"x:{xpos} | y:{ypos}");
        }

    else{
        newRoom.test(this.name,ref artifacts);
        Console.WriteLine($"x:{xpos} | y:{ypos}");
    }


        Move();
                
    }

public void checkArtifacts()
    {
        if (artifacts == 10)
        {

            Console.WriteLine( "GAME END!");

            
        }
    }




    public void playagain()
    {
        //WOULD LOOP PROGRAM
    }

}