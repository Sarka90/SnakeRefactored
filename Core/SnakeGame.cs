using System;
using System.Collections.Generic;
using System.Linq;

namespace SnakeRefactored.Core
{
    public class SnakeGame
    {
        private readonly IGameRenderer _renderer;
        private readonly IInputProvider _input;
        private readonly int _width;
        private readonly int _height;
        private readonly Random _random;
        private Position _head = null!;
        private List<Position> _body = null!;
        private Position _berry = null!;
        private Direction _direction;
        private int _score;
        private bool _isGameOver;

        public SnakeGame(IGameRenderer renderer, IInputProvider input, int width, int height)
        {
            _renderer = renderer;
            _input = input;
            _width = width;
            _height = height;
            _random = new Random();
            
            InitializeGame();
        }

        private void InitializeGame()
        {
            _head = new Position(_width / 2, _height / 2);
            _body = new List<Position>();
            _score = 5;
            _direction = Direction.Right;
            _isGameOver = false;
            SpawnBerry();
        }

        public void Run()
        {
            while (!_isGameOver)
            {
                Render();
                HandleInput();
                UpdateState();
            }
            
            _renderer.ShowGameOver(_score);
        }

        private void Render()
        {
            _renderer.Clear();
            _renderer.DrawBounds(_width, _height);
            _renderer.DrawBerry(_berry);
            _renderer.DrawSnake(_head, _body);
            _renderer.Refresh();
        }

        private void HandleInput()
        {
            _direction = _input.GetMovementDirection(_direction, 500);
        }

        private void UpdateState()
        {
            if (IsOutOfBounds(_head) || IsCollidingWithBody(_head))
            {
                _isGameOver = true;
                return;
            }

            if (_head == _berry)
            {
                _score++;
                SpawnBerry();
            }

            _body.Add(_head);
            if (_body.Count > _score)
            {
                _body.RemoveAt(0);
            }

            MoveHead();
        }

        private void MoveHead()
        {
            _head = _direction switch
            {
                Direction.Up => _head with { Y = _head.Y - 1 },
                Direction.Down => _head with { Y = _head.Y + 1 },
                Direction.Left => _head with { X = _head.X - 1 },
                Direction.Right => _head with { X = _head.X + 1 },
                _ => _head
            };
        }

        private bool IsOutOfBounds(Position pos) =>
            pos.X <= 0 || pos.X >= _width - 1 || pos.Y <= 0 || pos.Y >= _height - 1;

        private bool IsCollidingWithBody(Position pos) => 
            _body.Contains(pos);

        private void SpawnBerry()
        {
            _berry = new Position(_random.Next(1, _width - 2), _random.Next(1, _height - 2));
        }
    }
}