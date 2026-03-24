// string[3] puzzleDiff = {"easy","medium","hard"};
// int[3] puzzleTime = {20,40,60};

enemyRoom newRoom = new enemyRoom("scary room",false,0,0);

newRoom.test();
class Room
{
    private string _description;
    private bool _explored;
    private int _xPos;
    private int _yPos;
    public Room (string description, bool explored, int xPos, int Ypos)
    {
        _description = description;
        _explored = explored;
        _xPos = xPos;
        _yPos = Ypos;
    }
}

class enemyRoom : Room
{
    #pragma warning disable CS0649
    public struct Enemy
    {
        public string name;
        public int deaths;
        public int health;
    };
    #pragma warning restore CS0649
    
    // string[3] states = {{"relaxed"},{"agitated"},{"enraged"}};

    public Enemy[,] enemyList = new Enemy[3, 3]
    {
        {
            new Enemy {name="dog",health=10},
            new Enemy{name="chinchilla",health=10},
            new Enemy{name="rabbit",health=10}
        },
        {
            new Enemy {name="rat",health=20},
            new Enemy{name="goblin",health=20},
            new Enemy{name="baby zombie",health=20}
        },
        {
            new Enemy {name="skeleton",health=30},
            new Enemy{name="bull",health=30},
            new Enemy{name="zombie",health=30}
        }
    };
    Random rand = new Random();
    int _enemy;
    int _enemyGroup;
    int _state;

    public enemyRoom(string description, bool explored, int xPos, int Ypos) : base(description,explored,xPos,Ypos)
    {
        _enemyGroup = rand.Next(0,2);
        _enemy = rand.Next(0,2);
        _state = rand.Next(0,2);
    }

    public void test()
    {
        Enemy currentEnemy = enemyList[_enemyGroup,_enemy];
        Console.WriteLine($"a {currentEnemy.name} is approaching...");
    }

    public void options(string userInput)
    {
        if (userInput == "attack")
        {
            
        }else if (userInput == "befriend")
        {
            
        }else if (userInput == "flee")
        {
            
        } else
        {
            // return("you enterered an invalid query");
        }
    }
}
