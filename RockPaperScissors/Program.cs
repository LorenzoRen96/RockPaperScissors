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

    Console.WriteLine($"Computer chose: {computerChoice}");
    Console.WriteLine($"Your choice: {playerChoice}");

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

        case "paper":
            if (computerChoice == "rock")
            {
                Console.WriteLine("You win! Paper beats Rock.");
            }
            else if (computerChoice == "paper")
            {
                Console.WriteLine("It's a tie!");
            }
            else
            {
                Console.WriteLine("You lose! Scissors beats Paper.");
            }
            break;

        case "scissors":
            if (computerChoice == "rock")
            {
                Console.WriteLine("You lose! Rock beats Scissors.");
            }
            else if (computerChoice == "paper")
            {
                Console.WriteLine("You win! Scissors beats Paper.");
            }
            else
            {
                Console.WriteLine("It's a tie!");
            }
            break;
    }

    Console.WriteLine("Would you like to play again? (y/n): ");
    action = Console.ReadLine().ToLower();
    if (action == "y")
    {
        playAgain = true;
    }
    else 
    {
        playAgain = false;
    }
}
Console.WriteLine("Thanks for playing! Goodbye!");