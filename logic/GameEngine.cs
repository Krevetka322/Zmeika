using System;
using System.Collections.Generic;
using System.Text;

namespace Zmeika.logic
{
    internal class GameEngine
    {
        public enum Direction
        {
            Up,
            Down,
            Left,
            Right
        }

        public class SnakeGameEngine
        {
            private readonly int _maxCols;
            private readonly int _maxRows;

            public List<Point> Snake { get; private set; }
            public Direction CurrentDirection { get; private set; }
            public bool IsGameOver { get; private set; }
            private int _pendingGrowth = 0;

            public SnakeGameEngine(int fieldWidth, int fieldHeight, int cellSize = 20)
            {
                _maxCols = fieldWidth / cellSize;
                _maxRows = fieldHeight / cellSize;
                Reset();
            }

            public void Reset()
            {
                Snake = new List<Point>
            {
                new Point(5, 5), 

            };
                CurrentDirection = Direction.Right;
                IsGameOver = false;
            }

            public void ChangeDirection(Direction newDirection)
            {
                if (newDirection == Direction.Up && CurrentDirection == Direction.Down) return;
                if (newDirection == Direction.Down && CurrentDirection == Direction.Up) return;
                if (newDirection == Direction.Left && CurrentDirection == Direction.Right) return;
                if (newDirection == Direction.Right && CurrentDirection == Direction.Left) return;

                CurrentDirection = newDirection;
            }

            public bool Move(Point foodPosition)
            {
                if (IsGameOver) return false;

                Point head = Snake[0];
                Point newHead = head;

                switch (CurrentDirection)
                {
                    case Direction.Up: newHead.Y -= 1; break;
                    case Direction.Down: newHead.Y += 1; break;
                    case Direction.Left: newHead.X -= 1; break;
                    case Direction.Right: newHead.X += 1; break;
                }

                if (newHead.X < 0 || newHead.X >= _maxCols || newHead.Y < 0 || newHead.Y >= _maxRows)
                {
                    IsGameOver = true;
                    return false;
                }

                if (Snake.Contains(newHead))
                {
                    IsGameOver = true;
                    return false;
                }

                Snake.Insert(0, newHead);

                if (newHead == foodPosition)
                {
                    return true;
                }
                else
                {
                    Snake.RemoveAt(Snake.Count - 1);
                    return false;
                }
            }
            public void Grow(int segments)
            {
                _pendingGrowth += segments;
            }

            public bool Move()
            {
                if (IsGameOver) return false;

                Point head = Snake[0];
                Point newHead = head;

                switch (CurrentDirection)
                {
                    case Direction.Up: newHead.Y -= 1; break;
                    case Direction.Down: newHead.Y += 1; break;
                    case Direction.Left: newHead.X -= 1; break;
                    case Direction.Right: newHead.X += 1; break;
                }

                if (newHead.X < 0 || newHead.X >= _maxCols || newHead.Y < 0 || newHead.Y >= _maxRows || Snake.Contains(newHead))
                {
                    IsGameOver = true;
                    return false;
                }

                Snake.Insert(0, newHead);

                if (_pendingGrowth > 0)
                {
                    _pendingGrowth--;
                }
                else
                {
                    Snake.RemoveAt(Snake.Count - 1);
                }

                return true; 
            }
            public void Shrink(int segments)
            {
                if (_pendingGrowth > 0)
                {
                    int cancel = Math.Min(_pendingGrowth, segments);
                    _pendingGrowth -= cancel;
                    segments -= cancel;
                }

                while (segments > 0 && Snake.Count > 2)
                {
                    Snake.RemoveAt(Snake.Count - 1);
                    segments--;
                }
            }
        }
    }
}
