<<<<<<< HEAD
namespace game.stuff;



class puzzleRoom : Room{
    //puzzleRoom NewPuzzleRoom = new puzzleRoom("",false,0,0);

    int difficulty;
    long startTimeLong;
    long endTimeLong;

    public class Puzzles
    {
        public string question;
        public string answer;
        public bool seen;
    }
        public Puzzles[,] puzzleLists = new Puzzles[3, 3]
        {
            {//easy
                new Puzzles{question="How many days are there in a week?",answer="7", seen=false},
                new Puzzles{question="How many days are there in a year?",answer="365", seen=false},
                new Puzzles{question="How many hours are there in a day?",answer="24", seen=false},
            },{//medium
                new Puzzles{question="what is 12X12?",answer="144", seen=false},
                new Puzzles{question="what letter comes after s in the alphabet?", answer="t", seen=false},
                new Puzzles{question="What football team play at Pittodrie?", answer="aberdeen FC", seen=false},
            },
            {//hard
                new Puzzles{question="Pick a number between 1 and 10", answer="5", seen=false},
                new Puzzles{question="What day of the week is it when I am writting this", answer="tuesday", seen=false},
                new Puzzles{question="What is the team name of the developes of this game", answer="project opus", seen=false}
            }
        };
    

    Random rand = new Random();
    public puzzleRoom(string description, bool explored, int xPos, int yPos) : base(description, explored, xPos, yPos)
    {
        difficulty = rand.Next(0,3);
       

        startTimeLong = 0;
        endTimeLong = 0;  
    }
=======
// using System.Dynamic;
// using System.Runtime.CompilerServices;
// using System.Security;

// namespace game.stuff;
// // string[3] puzzleDiff = {"easy","medium","hard"};
// // int[3] puzzleTime = {20,40,60};

// //enemyRoom newRoom = new enemyRoom("scary room",false,0,0);
// //puzzleRoom PuzzleRoom = new puzzleRoom("All of the puzzles",false,0,0);

// // class Room
// // {
// //     private string _description;
// //     private bool _explored;
// //     private int _xPos;
// //     private int _yPos;
// //     public Room (string description, bool explored, int xPos, int Ypos)
// //     {
// //         _description = description;
// //         _explored = explored;
// //         _xPos = xPos;
// //         _yPos = Ypos;
// //     }
// // }

// class puzzleRoom : Room{
    
//     int difficulty;

//     public class Puzzles
//     {
//         public string question;
//         public string answer;
//         public bool seen;
//     }
//         public Puzzles[,] puzzleLists = new Puzzles[3, 3]
//         {
//             {//easy
//                 new Puzzles{question="How many days are there in a week?",answer="7", seen=false},
//                 new Puzzles{question="How many days are there in a year?",answer="365", seen=false},
//                 new Puzzles{question="How many hours are there in a day?",answer="24", seen=false},
//             },{//medium
//                 new Puzzles{question="what is 12X12?",answer="144", seen=false},
//                 new Puzzles{question="what letter comes after s in the alphabet?", answer="t", seen=false},
//                 new Puzzles{question="What football team play at Pittodrie?", answer="aberdeen FC", seen=false},
//             },
//             {//hard
//                 new Puzzles{question="Pick a number between 1 and 10", answer="5", seen=false},
//                 new Puzzles{question="What day of the week is it when I am writting this", answer="tuesday", seen=false},
//                 new Puzzles{question="What is the team name of the developes of this game", answer="project opus", seen=false}
//             }
//         };
    

//     Random rand = new Random();
//     public puzzleRoom(string description, bool explored, int xPos, int yPos) : base(description, explored, xPos, yPos)
//     {
//         difficulty = rand.Next(0,3);  
//     }
>>>>>>> 971790ab41ca816e745989910037b4d6a60b797a

//     public void displayQustions()
//     {
//         bool checkSeen = true;
//         int x = 0;
//         Console.WriteLine("Here is your question to earn youself an artifact.");
//         while (checkSeen)
//         {
//             Puzzles currentDifficulty = puzzleLists[difficulty, x];

<<<<<<< HEAD
        if (currentDifficulty.seen == false)
        {
            checkSeen = true;
            Console.WriteLine(currentDifficulty.question);
            DateTime startTime = DateTime.Now;
            //NewPuzzleRoom.startTime = NewPuzzleRoom.startTimeLong.ToSeconds;
            receiveAnswers(currentDifficulty, startTime);
        }
        else
            {
               x++; 
            }
        }// if they are all true set them all back to false
=======
//         if (currentDifficulty.seen == false)
//         {
//             checkSeen = true;
//             Console.WriteLine(currentDifficulty.question);
//             startTime = DateTime.Now();
//             receiveAnswers(currentDifficulty);
//         }
//         else
//             {
//                x++; 
//             }
//         }// if they are all true set them all back to false
>>>>>>> 971790ab41ca816e745989910037b4d6a60b797a
        
    
//     }
    
<<<<<<< HEAD
    public void receiveAnswers(Puzzles currentDifficulty, DateTime startTime)
    {
        Console.WriteLine("Happy days");
        // C program to demonstrate
// example of time() function.

        bool correctAnswer = true;
        while (correctAnswer)
        {
            string userAnswer = Console.ReadLine().ToLower();
            if(userAnswer == currentDifficulty.answer)
            {
                Console.Write("Well Done That is correct");
                correctAnswer = false;

                DateTime endTime= DateTime.Now;
                TimeSpan duration = endTime - startTime;
                int seconds = (int)duration.TotalSeconds;

                if((seconds <15 && this.difficulty == 0) || (seconds <30 && this.difficulty == 1) || (seconds <45 && this.difficulty == 2))
                {
                    Console.Write("add artifact");
                    correctAnswer = false;                
            }
            else
            {
                 Console.Write("wrong artifact");
                 
            }
        }
            
        }}
}
=======
//     public void receiveAnswers(Puzzles currentDifficulty)
//     {
//         Console.WriteLine("Happy days");
//         // C program to demonstrate
// // example of time() function.

//         bool correctAnswer = true;
//         while (correctAnswer)
//         {
//             string userAnswer = Console.ReadLine();
//             if(userAnswer.ToLower() == currentDifficulty.answer)
//             {
//                 Console.Write("Well Done That is correct");
//                 correctAnswer = false;
//                 endTime = DateTime.Now();
//                 if(((endTime - startTime) <15 && currentDifficulty.difficulty == 0) || ((endTime - startTime) <30 && currentDifficulty.difficulty == 1) || ((endTime - startTime) <45 && currentDifficulty.difficulty == 2))// easy quesiton
//                 {
//                     return true;
//             }
//             else
//             {
//                 return false;
//             }
//         }
            
//         //}
//         }}
// }
>>>>>>> 971790ab41ca816e745989910037b4d6a60b797a




