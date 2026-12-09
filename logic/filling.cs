using System;
using System.Collections.Generic;
using System.Text;

namespace Zmeika.logic
{
    public class filling
    {
        public class GridRenderer
        {
            public Bitmap CreateGrid(int width, int height, int cellSize = 20)
            {
                Bitmap bmp = new Bitmap(width, height);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Black);

                    using (Pen gridPen = new Pen(Color.DarkGray, 1))
                    {
                        for (int x = 0; x <= width; x += cellSize)
                        {
                            g.DrawLine(gridPen, x, 0, x, height);
                        }

                        for (int y = 0; y <= height; y += cellSize)
                        {
                            g.DrawLine(gridPen, 0, y, width, y);
                        }
                    }
                }

                return bmp;
            }
        }

    }
}
