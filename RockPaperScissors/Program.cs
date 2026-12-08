using System;

// Welcome to a simple game of Rock, Paper, Scissors!
// This program allows you to play against the computer.
// The rules are simple:
// Rock beats Scissors
// Scissors beats Paper
// Paper beats Rock
// Laser beats Rock, Paper, and Scissors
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

    while (playerChoice != "rock" && playerChoice != "paper" && playerChoice != "scissors" && playerChoice != "laser")
    {
        Console.WriteLine("Enter your choice (rock, paper, or scissors): ");
        playerChoice = Console.ReadLine().ToLower();
    }

    switch (rand.Next(1, 5))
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
        case 4:
            computerChoice = "laser";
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
            else if (computerChoice == "scissors")
            {
                Console.WriteLine("You win! Rock beats Scissors.");
            }
            else
            {
                Console.WriteLine("You lose! Laser beats Rock.");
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
            else if (computerChoice == "scissors")
            {
                Console.WriteLine("You lose! Scissors beats Paper.");
            }
            else
            {
                Console.WriteLine("You lose! Laser beats Paper.");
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
            else if (computerChoice == "scissors")
            {
                Console.WriteLine("It's a tie!");
            }
            else
            {
                Console.WriteLine("You lose! Laser beats Scissors.");
            }
            break;

        case "laser":
            if (computerChoice == "laser")
            {
                Console.WriteLine("It's a tie!");
            }
            else
            {
                Console.WriteLine("You win! Laser beats Rock, Paper, and Scissors.");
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