
using System.Runtime.CompilerServices;



Console.WriteLine("Enter Player Name");
string PlayerName = Console.ReadLine();

player Player01 = new player(PlayerName,0,0,0);



Player01.Move();





public class player
{
    private string name;
    public int artifacts;

    public int xpos;
    public int ypos;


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
        string Movement = Console.ReadLine();

        //valid intput check 
        string[] ValidMovements = {"up","down","left","right"};

        //if not loops until met
        while ( ValidMovements.Contains(Movement.ToLower()) != true)
        {
            Console.WriteLine("Please specify either \"up\",\"down\",\"left\" or \"right\"?");
            Movement = Console.ReadLine();
            
        }

        switch (Movement)
        {
            case ("up"):

             this.ypos =+ 1;
            //GENERATE ROOM ...
            break;

            case("down"):
            this.ypos =- 1;
            //GENERATE ROOM...
            break;

            case("left"):
            this.xpos =- 1;
            //GENERATE ROOM
            break;

            case("right"):
            this.xpos =+ 1;
            //GENERATE ROOM
            break;
        }
        

        
    }

    public void playagain()
    {
        //WOULD LOOP PROGRAM
    }





}
