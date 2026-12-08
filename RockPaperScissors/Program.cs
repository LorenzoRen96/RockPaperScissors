using System;

// Welcome to a simple game of Rock, Paper, Scissors!
// This program allows you to play against the computer.
// The rules are simple:
// Rock beats Scissors
// Scissors beats Paper
// Paper beats Rock
// Enjoy the game and have fun!


Random rand = new Random();
String playerChoice;
String computerChoice;
String action;
bool playAgain = true;

while (playAgain)
{
    playerChoice = "";
    computerChoice = "";
    action = "";

    while (playerChoice != "rock" && playerChoice != "paper" && playerChoice != "scissors")
    {
        Console.WriteLine("Enter your choice (rock, paper, or scissors): ");
        playerChoice = Console.ReadLine().ToLower();
    }

    switch (rand.Next(1, 4))
    {
        case 1:
            computerChoice = "rock";
            break;
        case 2:
            computerChoice = "paper";
            break;
        case 3:
            computerChoice = "scissors";
            break;
    }

    switch (playerChoice)
    {
        case "rock":
            if (computerChoice == "rock")
            {
                Console.WriteLine("It's a tie!");
            }
            else if (computerChoice == "paper")
            {
                Console.WriteLine("You lose! Paper beats Rock.");
            }
            else 
            { 
                Console.WriteLine("You win! Rock beats Scissors.");
            }
            break;
    }
}