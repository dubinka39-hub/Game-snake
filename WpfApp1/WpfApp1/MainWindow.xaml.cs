using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace SnakeWPF
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer gameTimer = new();

        private List<Point> snake = new();
        private Point food;

        private int directionX = 1;
        private int directionY = 0;

        private int cellSize = 20;

        private bool isPaused = false;

        private int score = 0;

        private Random random = new();

        public MainWindow()
        {
            InitializeComponent();

            gameTimer.Interval = TimeSpan.FromMilliseconds(120);
            gameTimer.Tick += GameLoop;

            KeyDown += OnKeyDown;
        }

        private void StartGame()
        {
            snake.Clear();

            snake.Add(new Point(5, 5));

            directionX = 1;
            directionY = 0;

            score = 0;

            SpawnFood();

            gameTimer.Start();
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            if (isPaused) return;

            MoveSnake();
            CheckCollision();
            Draw();
        }

        private void MoveSnake()
        {
            Point head = snake[0];

            Point newHead = new Point(
                head.X + directionX,
                head.Y + directionY
            );

            snake.Insert(0, newHead);

            if (newHead == food)
            {
                score++;
                ScoreText.Text = $"Score: {score}";
                SpawnFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }
        }

        private void CheckCollision()
        {
            Point head = snake[0];

            int maxX = (int)(GameCanvas.Width / cellSize);
            int maxY = (int)(GameCanvas.Height / cellSize);

            // walls
            if (head.X < 0 || head.Y < 0 ||
                head.X >= maxX || head.Y >= maxY)
            {
                GameOver();
            }

            // self
            for (int i = 1; i < snake.Count; i++)
            {
                if (snake[i] == head)
                {
                    GameOver();
                }
            }
        }

        private void GameOver()
        {
            gameTimer.Stop();

            MessageBox.Show(
                $"Game Over!\nScore: {score}",
                "Snake"
            );
        }

        private void SpawnFood()
        {
            int maxX = (int)(GameCanvas.Width / cellSize);
            int maxY = (int)(GameCanvas.Height / cellSize);

            food = new Point(
                random.Next(0, maxX),
                random.Next(0, maxY)
            );
        }

        private void Draw()
        {
            GameCanvas.Children.Clear();

            // food
            Rectangle foodRect = new Rectangle
            {
                Width = cellSize,
                Height = cellSize,
                Fill = Brushes.Red
            };

            Canvas.SetLeft(foodRect, food.X * cellSize);
            Canvas.SetTop(foodRect, food.Y * cellSize);

            GameCanvas.Children.Add(foodRect);

            // snake
            for (int i = 0; i < snake.Count; i++)
            {
                Rectangle rect = new Rectangle
                {
                    Width = cellSize,
                    Height = cellSize,
                    Fill = i == 0 ? Brushes.LimeGreen : Brushes.Green
                };

                Canvas.SetLeft(rect, snake[i].X * cellSize);
                Canvas.SetTop(rect, snake[i].Y * cellSize);

                GameCanvas.Children.Add(rect);
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Up && directionY != 1)
            {
                directionX = 0;
                directionY = -1;
            }

            if (e.Key == Key.Down && directionY != -1)
            {
                directionX = 0;
                directionY = 1;
            }

            if (e.Key == Key.Left && directionX != 1)
            {
                directionX = -1;
                directionY = 0;
            }

            if (e.Key == Key.Right && directionX != -1)
            {
                directionX = 1;
                directionY = 0;
            }

            if (e.Key == Key.Space)
            {
                isPaused = !isPaused;
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            isPaused = !isPaused;
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
        }
    }
}