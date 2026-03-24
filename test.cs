int x=3;
int y=3;

int[][] playerPos = [x][y];
string[5][5] x;
{}

x[0][2];




abstract class baseRoom
{

    public baseRoom(int explored, string description)
    {
        Console.WriteLine("x");
    }
        
    }
}

class enemyRoom : baseRoom
{
    string enemyName;
    enemyRoom(int enemies, string enemyName)
    {
        
    }

    public void printScenario()
    {
        Console.WriteLine($"{enemyName} is aggressive what do you do");
    }
}

baseRoom x = new baseRoom()

x.explored = true;

enemyRoom y = new enemyRoom()

