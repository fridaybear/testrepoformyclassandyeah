using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using Microsoft.VisualBasic;
namespace game.stuff;

public class endSequence
{

    public void endPreset(string Ending)
    {
        Console.Write("\n");

        if(Ending == "outOfTime")
        {
            Console.WriteLine("you ran out of time and got sent back in your timeMachine!");
        } else if (Ending == "death")
        {
            Console.WriteLine("You met your fate and never returned back to the future...");
        } else if(Ending == "hurt")
        {
            Console.WriteLine("You got wounded and returned with a scar across your eye");
        } else if (Ending == "good")
        {
            Console.WriteLine("You return victorious and undefeated!");
        } else if (Ending == "very good")
        {
            Console.WriteLine("You returned, and with trothes of artifacts to show for it");
        } else if (Ending == "secret")
        {
            Console.WriteLine("You discovered the secret ending...");
        }

        Console.Write("\n");
    }
    public void leaderBoard(int artifacts, string PlayerName)
    {
        File.AppendAllText("leaderBoard.txt",$"{artifacts.ToString()}-{PlayerName}\n");

        int noLines = File.ReadAllText("leaderboard.txt").Split('\n').Length - 1;

        string[] linesIndex = File.ReadAllLines("leaderboard.txt");
        string[] namesIndex = new string[noLines];
        int[] scoreIndex = new int[noLines];

        for (int i=0; i < noLines; i++)
        {
            string[] sections = linesIndex[i].Split('-');

            namesIndex[i] = sections[1].Trim();
            scoreIndex[i] = int.Parse(sections[0].Trim());

            for (int j=0; j < i; j++)
            {
                if(scoreIndex[i] > scoreIndex[j])
                {
                    int tempScore = scoreIndex[j];
                    scoreIndex[j] = scoreIndex[i];
                    scoreIndex[i] = tempScore;

                    string tempName = namesIndex[j];
                    namesIndex[j] = namesIndex[i];
                    namesIndex[i] = tempName;
                }
            }


        }

        for (int i=0; i < 5; i++)
        {
            switch (i)
            {
                case 0:
                Console.BackgroundColor = ConsoleColor.White;
                break;

                case 1:
                Console.BackgroundColor = ConsoleColor.DarkGray;
                break;

                default:
                Console.BackgroundColor = ConsoleColor.Black;
                break;

            }
            Console.Write($"{i + 1}: {namesIndex[i]} - {scoreIndex[i]}");
            Console.ResetColor();
            Console.WriteLine();
        }

        Console.WriteLine($"\n{PlayerName} - {artifacts}");


    }

}