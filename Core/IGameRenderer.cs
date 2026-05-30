using System.Collections.Generic;

namespace SnakeRefactored.Core
{
    public interface IGameRenderer
    {
        void Clear();
        void DrawBounds(int width, int height);
        void DrawSnake(Position head, IEnumerable<Position> body);
        void DrawBerry(Position berry);
        void ShowGameOver(int score);
        void Refresh();
    }
}