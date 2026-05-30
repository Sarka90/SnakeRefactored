using System;
using SnakeRefactored.Core;

namespace SnakeRefactored.ConsoleUI
{
    public class ConsoleInput : IInputProvider
    {
        public Direction GetMovementDirection(Direction currentDirection, int timeoutMilliseconds)
        {
            DateTime startTime = DateTime.Now;
            Direction newDirection = currentDirection;
            bool keyPressedThisTurn = false;

            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMilliseconds)
            {
                if (Console.KeyAvailable && !keyPressedThisTurn)
                {
                    var key = Console.ReadKey(true).Key;
                    newDirection = key switch
                    {
                        ConsoleKey.UpArrow when currentDirection != Direction.Down => Direction.Up,
                        ConsoleKey.DownArrow when currentDirection != Direction.Up => Direction.Down,
                        ConsoleKey.LeftArrow when currentDirection != Direction.Right => Direction.Left,
                        ConsoleKey.RightArrow when currentDirection != Direction.Left => Direction.Right,
                        _ => newDirection
                    };
                    keyPressedThisTurn = true;
                }
            }

            return newDirection;
        }
    }
}