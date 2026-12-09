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
            private readonly PictureBox _scissorsBox;

            public Point NormalFoodPosition { get; private set; }
            public Point GoldenFoodPosition { get; private set; }
            public bool IsGoldenActive { get; private set; } = false;

            public Point ScissorsPosition { get; private set; }
            public bool IsScissorsActive { get; private set; } = false;

            public FoodManager(PictureBox field, int cellSize = 20)
            {
                _field = field;
                _cellSize = cellSize;

                _normalFoodBox = CreateItemBox("apple.jpg", true);

                _goldenFoodBox = CreateItemBox("gold_apple.jpg", false);

                _scissorsBox = CreateItemBox("scissors.png", false);
            }

            private PictureBox CreateItemBox(string fileName, bool visible)
            {
                PictureBox box = new PictureBox
                {
                    Size = new Size(_cellSize, _cellSize),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent,
                    Image = Image.FromFile(Path.Combine("img", fileName)),
                    Visible = visible
                };
                _field.Controls.Add(box);
                box.BringToFront();
                return box;
            }

            public void SpawnNormalFood(List<Point> snakeCoordinates)
            {
                Point newPos = GetFreeCell(snakeCoordinates);
                NormalFoodPosition = newPos;
                _normalFoodBox.Location = new Point(newPos.X * _cellSize, newPos.Y * _cellSize);
            }

            public void SpawnGoldenFood(List<Point> snakeCoordinates)
            {
                Point newPos = GetFreeCell(snakeCoordinates);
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

            public void SpawnScissors(List<Point> snakeCoordinates)
            {
                Point newPos = GetFreeCell(snakeCoordinates);
                ScissorsPosition = newPos;
                _scissorsBox.Location = new Point(newPos.X * _cellSize, newPos.Y * _cellSize);

                IsScissorsActive = true;
                _scissorsBox.Visible = true;
                _scissorsBox.BringToFront();
            }

            public void HideScissors()
            {
                IsScissorsActive = false;
                _scissorsBox.Visible = false;
            }

            // Поиск свободной клетки (не занятой змейкой, яблоками или ножницами)
            private Point GetFreeCell(List<Point> snakeCoordinates)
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
                while (snakeCoordinates.Contains(newPos)
                    || newPos == NormalFoodPosition
                    || (IsGoldenActive && newPos == GoldenFoodPosition)
                    || (IsScissorsActive && newPos == ScissorsPosition));

                return newPos;
            }
        }
    }
}
