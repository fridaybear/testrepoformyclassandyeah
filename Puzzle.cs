class puzzleRoom : room{
    public struct puzzle
    {
        string quesiton;
        string answer;
        int timeLimit;

    }

    string[3] difficulty = {{"easy"},{"medium"},{"hard"}};
    puzzle[,] puzzleLists = new puzzle[3, 3]
    {
        {
            new puzzle{question="How many days are there in a week?",answer="7"},
            new puzzle{question="How many days are there in a year?",answer="365"},
            new puzzle{question="How many hours are there in a day?",answer="24"},
        },{
            new puzzle{question="what is 12X12?",answer="144"},
            new puzzle{question="what letter comes after s in the alphabet?", answer="t"},
            new puzzle{question="What football team play at Pittodrie?", answer="Aberdeen FC"},
        },
        {
            new puzzle{quesion="Pick a number between 1 and 10", answer="5"},
            new puzzle{quesion="What day of the week is it when I am writting this", answer="Tuesday"},
            new puzzle{quesiotn="What is the team name of the developes of this game", answer="project opus"}
        }
    };

      Random rand = new Random();
    public puzzleRoom(string description, bool explored, int xPos, int ypos) : base(description, explored, xPos, Ypos)
    {
        _difficulty = Random.Next(0,2);
        QandA = Random.Next(0,2);

    }
    


}