using System;
using System.Text;

namespace Zmeika.logic
{
    internal class create_food
    {
        public class FoodManager
        {
            private readonly PictureBox _field;
            private readonly int _cellSize;
            private readonly Random _random = new Random();

            private readonly PictureBox _normalFoodBox;
            private readonly PictureBox _goldenFoodBox;

            public Point NormalFoodPosition { get; private set; }
            public Point GoldenFoodPosition { get; private set; }
            public bool IsGoldenActive { get; private set; } = false;

            public FoodManager(PictureBox field, int cellSize = 20)
            {
                _field = field;
                _cellSize = cellSize;

                // Обычное яблоко
                _normalFoodBox = new PictureBox
                {
                    Size = new Size(_cellSize, _cellSize),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent,
                    Image = Image.FromFile(Path.Combine("img", "apple.jpg"))
                };
                _field.Controls.Add(_normalFoodBox);
                _normalFoodBox.BringToFront();

                // Золотое яблоко (скрыто до спавна)
                _goldenFoodBox = new PictureBox
                {
                    Size = new Size(_cellSize, _cellSize),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent,
                    Image = Image.FromFile(Path.Combine("img", "gold_apple.jpg")),
                    Visible = false
                };
                _field.Controls.Add(_goldenFoodBox);
                _goldenFoodBox.BringToFront();
            }

            public void SpawnNormalFood(List<Point> snakeCoordinates)
            {
                Point newPos = GetFreeCell(snakeCoordinates, IsGoldenActive ? GoldenFoodPosition : (Point?)null);
                NormalFoodPosition = newPos;
                _normalFoodBox.Location = new Point(newPos.X * _cellSize, newPos.Y * _cellSize);
            }

            public void SpawnGoldenFood(List<Point> snakeCoordinates)
            {
                Point newPos = GetFreeCell(snakeCoordinates, NormalFoodPosition);
                GoldenFoodPosition = newPos;
                _goldenFoodBox.Location = new Point(newPos.X * _cellSize, newPos.Y * _cellSize);

                IsGoldenActive = true;
                _goldenFoodBox.Visible = true;
                _goldenFoodBox.BringToFront();
            }

            public void HideGoldenFood()
            {
                IsGoldenActive = false;
                _goldenFoodBox.Visible = false;
            }

            private Point GetFreeCell(List<Point> snakeCoordinates, Point? occupiedCell)
            {
                int maxCols = _field.Width / _cellSize;
                int maxRows = _field.Height / _cellSize;
                Point newPos;

                do
                {
                    int x = _random.Next(0, maxCols);
                    int y = _random.Next(0, maxRows);
                    newPos = new Point(x, y);
                }
                while (snakeCoordinates.Contains(newPos) || (occupiedCell.HasValue && newPos == occupiedCell.Value));

                return newPos;
            }
        }
    }
}
