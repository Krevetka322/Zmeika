using System;
using System.Collections.Generic;
using System.Text;

namespace Zmeika.logic
{
    public class creation_of_a_snake
    {
        public class SnakeViewManager
        {
            private readonly PictureBox _field;
            private readonly int _cellSize;
            private readonly List<PictureBox> _snakeParts = new List<PictureBox>();

            private readonly Image _headImage;
            private readonly Image _bodyImage;

            public SnakeViewManager(PictureBox field, int cellSize = 20)
            {
                _field = field;
                _cellSize = cellSize;

                _headImage = Image.FromFile(Path.Combine("img", "head.jpg"));
                _bodyImage = Image.FromFile(Path.Combine("img", "body.png"));
            }

            public void UpdateSnakeVisuals(List<Point> snakeCoordinates)
            {
                while (_snakeParts.Count < snakeCoordinates.Count)
                {
                    PictureBox part = new PictureBox
                    {
                        Size = new Size(_cellSize, _cellSize),
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        BackColor = Color.Transparent
                    };

                    _snakeParts.Add(part);
                    _field.Controls.Add(part);
                    part.BringToFront();
                }

                // 2. НОВОЕ: Скрываем лишние PictureBox, если змейку укоротили ножницами
                for (int i = snakeCoordinates.Count; i < _snakeParts.Count; i++)
                {
                    _snakeParts[i].Visible = false;
                }

                // 3. Показываем и расставляем актуальные сегменты
                for (int i = 0; i < snakeCoordinates.Count; i++)
                {
                    _snakeParts[i].Visible = true;
                    _snakeParts[i].Location = new Point(
                        snakeCoordinates[i].X * _cellSize,
                        snakeCoordinates[i].Y * _cellSize
                    );

                    _snakeParts[i].Image = (i == 0) ? _headImage : _bodyImage;
                }
            }
            public void Clear()
            {
                foreach (var part in _snakeParts)
                {
                    _field.Controls.Remove(part);
                    part.Dispose();
                }
                _snakeParts.Clear();
            }
        }
    }
}
