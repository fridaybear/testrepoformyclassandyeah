namespace game.stuff;
public class Room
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

public class enemyRoom : Room
{
    #pragma warning disable CS0649
    public struct Enemy
    {
        public string name;
        public int deaths;
        public int health;
    };
    #pragma warning restore CS0649

    string[] states = {"apathetic","agitated","enraged"};
    string[] wordVarients1 = {"attacked","charged","slashed","strike"};
    string[] wordVarients2 = {"scarred","mangled","maimed","mutilated","wounded"};
    string[] wordVarients3 = {"scraped","grazed","nicked"};
    string[] wordVarients4 = {"escaped","outran","evaded","circumvented"};


    public Enemy[,] enemyList = new Enemy[3, 3]
    {
        {
            new Enemy {name="dog",health=10},
            new Enemy{name="chinchilla",health=10},
            new Enemy{name="rabbit",health=10}
        },
        {
            new Enemy {name="rogue caveman",health=20},
            new Enemy{name="goblin",health=20},
            new Enemy{name="baby zombie",health=20}
        },
        {
            new Enemy {name="skeleton",health=30},
            new Enemy{name="dinosaur",health=30},
            new Enemy{name="zombie",health=30}
        }
    };
    public Random rand = new Random();
    int _enemy;
    int _enemyGroup;
    int _damage = 5;
    string _state;
    Enemy currentEnemy;
    endSequence endSeq = new endSequence();

    public enemyRoom(string description, bool explored, int xPos, int Ypos) : base(description,explored,xPos,Ypos)
    {
        _state = states[rand.Next(0,3)];
        _enemyGroup = rand.Next(0,3);
        _enemy = rand.Next(0,3);
    }

    void gainArtifacts(ref int artifacts)
    {

        int numArtifactsGained = rand.Next(2,5);

        Console.BackgroundColor = ConsoleColor.Green;
        Console.Write($"you gained {numArtifactsGained} artifacts!");
        Console.ResetColor();
        artifacts += numArtifactsGained;
    }

    public bool invalidInput = false;

    public void test(string username, ref int artifacts)
    {
        currentEnemy = enemyList[_enemyGroup,_enemy];
        Console.WriteLine($"an {_state} {currentEnemy.name} is approaching...\n");
        Console.BackgroundColor = ConsoleColor.Red; Console.Write("[attack]");
        Console.BackgroundColor = ConsoleColor.Green; Console.Write("[befriend]");
        Console.BackgroundColor = ConsoleColor.Gray; Console.Write("[flee]");
        Console.ResetColor(); Console.Write("\nwhat do you want to do?: ");

        string userInput = Console.ReadLine();
        options(userInput, username,ref artifacts);
        
    }

    bool isDead = false;

    public void options(string? userInput, string username, ref int artifacts)
    {
        Console.Clear();
        if (userInput == "attack")
        {
            Console.WriteLine($"you {wordVarients1[rand.Next(0,4)]} the {currentEnemy.name} dealing {_damage} damage");
            currentEnemy.health -= _damage;

            int randomDec = rand.Next(0,1);
            
            if (currentEnemy.health <= 0)
            {
                Console.WriteLine($"you slaughtered the {currentEnemy.name}");
                gainArtifacts(ref artifacts);
            } else if (currentEnemy.health <= (currentEnemy.health + _damage) / 2)
            {  
                if(randomDec == 0 && _state == "apathetic")
                {
                    Console.WriteLine($"this {wordVarients2[rand.Next(0,5)]} the {currentEnemy.name}, you scared it so much it will never bother you again");
                    gainArtifacts(ref artifacts);
                }
                else if(randomDec == 1 && _state == "apathetic")
                { Console.WriteLine($"this {wordVarients2[rand.Next(0,5)]} the {currentEnemy.name}, it tried to attack you but missed"); }
                else if(randomDec >= 0 && _state == "enraged")
                {
                    Console.WriteLine($"this {wordVarients2[rand.Next(0,5)]} the {currentEnemy.name} and its rage lead it to murder you");
                    isDead = true;
                }
                else if(randomDec == 0)
                { Console.WriteLine($"this {wordVarients2[rand.Next(0,5)]} the {currentEnemy.name} leading it to flee "); }
                else if(randomDec == 1)
                { Console.WriteLine($"this {wordVarients2[rand.Next(0,5)]} the {currentEnemy.name} making it attacked and murdered you."); 
                isDead = true;}
            } else
            {
                if (_state == "enraged")
                {
                    Console.WriteLine($"this {wordVarients3[rand.Next(0,3)]} the {currentEnemy.name} leading it to brutally murder you");
                    isDead = true;
                } else if (_state == "apathetic" && randomDec == 0)
                {
                    Console.WriteLine($"this {wordVarients3[rand.Next(0,3)]} the {currentEnemy.name} so it lazily killed you");
                    isDead = true;
                } else if (_state == "apathetic" && randomDec == 1)
                {
                    Console.WriteLine($"this {wordVarients3[rand.Next(0,3)]} the {currentEnemy.name}, it didn't notice and ignores you.");
                } else
                {
                    Console.WriteLine($"this {wordVarients3[rand.Next(0,3)]} the {currentEnemy.name} and it quickly murdered you");
                    isDead = true;
                }
            }
        }
        else if (userInput == "befriend")
        {
            switch (_state)
            {
                case "apathetic":
                    Console.WriteLine($"you befriended the {currentEnemy.name}\n");
                    gainArtifacts(ref artifacts);

                break;

                case "agitated":
                    if(rand.Next(0,2) == 0)
                    {
                        Console.WriteLine($"you could not befriend the {currentEnemy.name} leading it to murder you");
                        isDead = true;
                    } else
                    {
                        Console.WriteLine($"you befriended the {currentEnemy.name}");
                        gainArtifacts(ref artifacts);
                    }
                    break;

                case "enraged":
                    Console.WriteLine("you were not able to befriend the enemy and it murdered you");
                    isDead = true;
                    break;
                
                default:
                break;
            }
        }else if (userInput == "flee")
        {
            int fleeProbability = rand.Next(0,2);
            if(fleeProbability == 0)
            {
                Console.WriteLine($"you {wordVarients4[rand.Next(0,4)]} the {currentEnemy.name}");
            }
            else if (fleeProbability == 1)
            {
                Console.WriteLine($"you were unable to {wordVarients4[rand.Next(0,4)]} the {currentEnemy.name}");
            } 
            else if (fleeProbability == 2)
            {
                Console.WriteLine($"you were unable to {wordVarients4[rand.Next(0,4)]} the {currentEnemy.name} and it murdered you.");
                isDead = true;
            }   
        } else
        {
            Console.BackgroundColor = ConsoleColor.Red; Console.Write("invalid input: try again");
            Console.ResetColor(); Console.Write("\n");
            test(username, ref artifacts);
        }

        if (isDead == true)
        {
            endSeq.endPreset("death");
            endSeq.leaderBoard(artifacts,username);
        }

        Console.Write("\n");
    }
}