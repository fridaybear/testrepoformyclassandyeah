/*
Puzzle[] PuzzleRooms = new Puzzle[0]();
Puzzle[] PuzzleRooms = new Puzzle[1]();
Puzzle[] PuzzleRooms = new Puzzle[2]();

Enemy[] EnemyRooms = new Puzzle[0]();
Enemy[] EnemyRooms = new Puzzle[1]();
Enemy[] EnemyRooms = new Puzzle[2]();

Safe[] SafeRoom = new Safe();

Player Player = new Player();

Random rnd = new Random();

bool run = true;
bool validDirection = false;
bool completed = false
while run{
    Console.WriteLine("INTRO TEXT")
    while (validDirection){
     Console.WriteLine("PROMPT TO GET DRIRECTION);
    string? direction = Console.ReadLine();
    direction = upper.direction
    if(direction=="LEFT") |&& (direction=="RIGHT") && (direction=="DOWN") && (direction=="UP"){
        roomtypeNum = Random.Shared.Next(100);
        roomstateNum = Random.Shared.Next(100);
        validDirection = true;
    }
   
    //randomate roomstate
    if (roomtypeNum >=0 && roomtypeNum <=25){
        roomtype = 0
    } else if (roomtypeNum >=26 && roomtypeNum <=85){
        roomtype = 1
    } else {
        roomtype = 2
    }

    if (roomstateeNum >=0 && roomstateeNum <=25){
        roomState = 0
    } else if (roomstateNum >=26 && roomstateNum <=85){
        roomState = 1
    } else {
        roomState = 2
    }

    if (roomtype == 2){ // puzzle 
        SafeRoom[0].displayDialog()
    } else if (roomtype == 1){ // puzzleroom
        if roomState == 0{
        maxTime = 15
        } else if roomState == 1 {
        maxTime = 30} else {
        maxTime = 40}
        PuzzleRoom[roomState][0].displayDialog()
        PuzzleRoom[roomState][0].displayPuzzle()
        startTimer(No idea how to do this)
        while time>maxTime()
            string ? answer = Console.ReadLine()
            if PuzzleRoom[roomState].getAnswer() == answer{
                player.addArtifact()
                Completed = true
            }
        if completed = false{
            end
        } else {
        while getoptionsAgain == false{
        EnemyRoom[roomState][0].displayOptions()
            string ? EnemyRoomOption = Console.Readline()
            if EnemyRoomOption == "Flee" && EnemyRoomOption == "Attack" && EnemyRoomOption == "Tame"{
                getOptionsAgain= true}
        }

        [LOGIC OF ENEMY RESULT]
            
        } 
    } 
    
}

*/