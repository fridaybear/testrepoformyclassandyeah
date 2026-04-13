using game.stuff;

enemyRoom newRoom = new enemyRoom("scary room",false,0,0);

string playerName = utilites.startScript();

player Player01 = new player(playerName,0,0,0);

// endSequence endSeq = new endSequence("good");

// endSeq.leaderBoard(300,"ash");

Player01.Move();
