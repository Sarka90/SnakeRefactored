using System;
using SnakeRefactored.Core;
using SnakeRefactored.ConsoleUI;

namespace SnakeRefactored
{
    class Program
    {
        static void Main(string[] args)
        {
            int gameWidth = 32;
            int gameHeight = 16;

            if (OperatingSystem.IsWindows())
            {
                Console.WindowWidth = gameWidth;
                Console.WindowHeight = gameHeight;
            }

            IGameRenderer renderer = new ConsoleRenderer();
            IInputProvider input = new ConsoleInput();
            
            SnakeGame game = new SnakeGame(renderer, input, gameWidth, gameHeight);
            game.Run();
        }
    }
}
