string[3] puzzleDiff = {"easy","medium","hard"};
int[3] puzzleTime = {20,40,60};

class room
{
    private string _description;
    private bool _explored;
    private int _xPos;
    private int _yPos;
    void room(string description, bool explored, int xPos, int Ypos)
    {
        _description = description;
        _explored = explored;
        _xPos = xPos;
        _yPos = Ypos;
    }
}

class enemyRoom : room
{
    public struct Enemy
    {
        string name;
        int deaths;
        int health;
    };
    string[3] states = {{"relaxed"},{"agitated"},{"enraged"}};

    Enemy[,] enemyList = new Enemy[3, 3]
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
    string _enemy;
    string _enemyGroup;
    string _state;

    enemyRoom()
    {
        _enemyGroup = rand.Next(0,2);
        _enemy = rand.Next(0,2);
        _state = rand.Next(0,2);
    }

    string options(string userInput)
    {
        if (userInput == "attack")
        {
            
        }else if (userInput == "befriend")
        {
            
        }else if (userInput == "flee")
        {
            
        } else
        {
            return("you enterered an invalid query");
        }
    }
}
