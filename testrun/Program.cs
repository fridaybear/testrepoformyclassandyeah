using game.stuff;

enemyRoom newRoom = new enemyRoom("scary room",false,0,0);

string playerName = utilites.startScript();

player Player01 = new player(playerName,0,0,0);

Player01.Move();

newRoom.test();

string? userInput = Console.ReadLine();

newRoom.options(userInput);