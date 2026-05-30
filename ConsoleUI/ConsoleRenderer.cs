using System;
using System.Collections.Generic;
using SnakeRefactored.Core;

namespace SnakeRefactored.ConsoleUI
{
    public class ConsoleRenderer : IGameRenderer
    {
        public void Clear() => Console.Clear();

        public void DrawBounds(int width, int height)
        {
            Console.ForegroundColor = ConsoleColor.White;
            for (int i = 0; i < width; i++)
            {
                DrawAt(i, 0, "■");
                DrawAt(i, height - 1, "■");
            }
            for (int i = 0; i < height; i++)
            {
                DrawAt(0, i, "■");
                DrawAt(width - 1, i, "■");
            }
        }

        public void DrawSnake(Position head, IEnumerable<Position> body)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            foreach (var part in body)
            {
                DrawAt(part.X, part.Y, "■");
            }
            
            Console.ForegroundColor = ConsoleColor.Red;
            DrawAt(head.X, head.Y, "■");
        }

        public void DrawBerry(Position berry)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            DrawAt(berry.X, berry.Y, "■");
        }

        public void ShowGameOver(int score)
        {
            int width = Console.WindowWidth;
            int height = Console.WindowHeight;
            DrawAt(width / 5, height / 2, $"Game over, Score: {score}");
            Console.SetCursorPosition(width / 5, height / 2 + 1);
        }

        public void Refresh()
        {
            Console.CursorVisible = false;
        }

        private void DrawAt(int x, int y, string symbol)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(symbol);
        }
    }
}