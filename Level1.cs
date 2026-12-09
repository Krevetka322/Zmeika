using System;
using System.Drawing;
using System.Windows.Forms;
using Zmeika.logic;
using static Zmeika.logic.create_food;
using static Zmeika.logic.creation_of_a_snake;
using static Zmeika.logic.filling;
using static Zmeika.logic.GameEngine;

namespace Zmeika
{
    public partial class Level1 : Form
    {
        public readonly GridRenderer gridRenderer = new GridRenderer();
        private SnakeViewManager _snakeView;
        private FoodManager _foodManager;
        private SnakeGameEngine _engine;
        private readonly int _cellSize = 20;

        private const int NormalSpeed = 150;
        private const int BoostSpeed = 80;
        private int _boostTicksLeft = 0;

        public Level1()
        {
            InitializeComponent();
        }

        private void Level1_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = gridRenderer.CreateGrid(pictureBox1.Width, pictureBox1.Height, _cellSize);

            _engine = new SnakeGameEngine(pictureBox1.Width, pictureBox1.Height, _cellSize);
            _snakeView = new SnakeViewManager(pictureBox1, _cellSize);
            _foodManager = new FoodManager(pictureBox1, _cellSize);

            _snakeView.UpdateSnakeVisuals(_engine.Snake);
            _foodManager.SpawnNormalFood(_engine.Snake);

            timer1.Interval = NormalSpeed;
            timer1.Start();

            timer2.Interval = 10000; 
            timer2.Start();

            timer3.Interval = 15000; 
            timer3.Start();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Up:
                case Keys.W:
                    _engine.ChangeDirection(Direction.Up);
                    return true;
                case Keys.Down:
                case Keys.S:
                    _engine.ChangeDirection(Direction.Down);
                    return true;
                case Keys.Left:
                case Keys.A:
                    _engine.ChangeDirection(Direction.Left);
                    return true;
                case Keys.Right:
                case Keys.D:
                    _engine.ChangeDirection(Direction.Right);
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (_boostTicksLeft > 0)
            {
                _boostTicksLeft--;
                if (_boostTicksLeft == 0)
                {
                    timer1.Interval = NormalSpeed;
                }
            }

            bool moved = _engine.Move();

            if (!moved || _engine.IsGameOver)
            {
                timer1.Stop();
                timer2.Stop();
                timer3.Stop();
                MessageBox.Show("Игра окончена! Врезались.");
                return;
            }

            Point head = _engine.Snake[0];

            if (head == _foodManager.NormalFoodPosition)
            {
                _engine.Grow(1);
                _foodManager.SpawnNormalFood(_engine.Snake);
            }

            if (_foodManager.IsGoldenActive && head == _foodManager.GoldenFoodPosition)
            {
                _engine.Grow(2);
                _foodManager.HideGoldenFood();

                timer1.Interval = BoostSpeed;
                _boostTicksLeft = 35;
            }

            if (_foodManager.IsScissorsActive && head == _foodManager.ScissorsPosition)
            {
                _engine.Shrink(2);
                _foodManager.HideScissors();
            }

            _snakeView.UpdateSnakeVisuals(_engine.Snake);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (!_foodManager.IsGoldenActive && !_engine.IsGameOver)
            {
                _foodManager.SpawnGoldenFood(_engine.Snake);
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            if (!_foodManager.IsScissorsActive && !_engine.IsGameOver)
            {
                _foodManager.SpawnScissors(_engine.Snake);
            }
        }
    }
}
