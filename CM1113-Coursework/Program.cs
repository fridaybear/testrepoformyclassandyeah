using System.Runtime.Intrinsics.X86;


// Puzzle rooms
List<Puzzle> puzzleRooms0 = new List<Puzzle>();
List<Puzzle> puzzleRooms1 = new List<Puzzle>();
List<Puzzle> puzzleRooms2 = new List<Puzzle>();

// Enemy rooms
List<Enemy> enemyRooms0 = new List<Enemy>();
List<Enemy> enemyRooms1 = new List<Enemy>();
List<Enemy> enemyRooms2 = new List<Enemy>();

// Safe room
List<Safe> safeRoom = new List<Safe>();

Player Player = new Player();

Random rnd = new Random();

bool run = true;
bool validDirection = false;
bool completed = false;
while (run){
    Console.WriteLine("INTRO TEXT");
    while (validDirection){
     Console.WriteLine("PROMPT TO GET DRIRECTION");
    string? direction = Console.ReadLine();
    string direction = direction.ToUpper();
    if(direction=="LEFT"){ 
        Player.goLeft();
        validDirection = true;
        } else if (direction=="RIGHT"){ 
        Player.goRight();
        validDirection = true;
        }else if (direction=="UP"){ 
        Player.goUp();
        validDirection = true;}
        else if (direction=="DOWN"){ 
        Player.goDown();
        validDirection = true;
    }

    if (validDirection)
        {
            roomStateNum = rnd.Next(0, 100); 
        }
   


    if (roomstateeNum >=0 && roomstateeNum <=25){
        maxTime = 15;
    } else if (roomstateNum >=26 && roomstateNum <=85){
        maxTime = 30;
    } else {
        maxTime = 40;
    }

    if (roomtype == 2){ // puzzle 
        SafeRoom[0].displayDialog();
    } else if (roomtype == 1){ // puzzleroom

        PuzzleRoom[roomState][0].displayDialog();
        PuzzleRoom[roomState][0].displayPuzzle();
        //startTimer(No idea how to do this)
        /*
        while (time > maxTime())
            {
                string ? answer = Console.ReadLine()
            if PuzzleRoom[roomState].getAnswer() == answer{
                player.addArtifact()
                Completed = true
            }
        if completed = false{
            end
        }*/
            }
             else {
                // Enemy logic
            
        } 
    } 
    
}

