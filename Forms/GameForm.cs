using GlitchMazeExe.GameObjects;
using GlitchMazeExe.Managers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace GlitchMazeExe.Forms
{
    // GameForm manages game objects and managers, showing composition
    public partial class GameForm : Form
    {
        // Core game objects — composition: GameForm contains all of these
        private Player _player;
        private List<Enemy> _enemies;
        private List<Coin> _coins;
        private MapLoader _map;
        private GameManager _gameManager;
        private ScoreManager _scoreManager;
        private HUD.HUD _hud;
        private int _currentLevel;

        // Managers for input and collision
        private InputManager _inputManager;
        private CollisionManager _collisionManager;

        // Game loop timer
        private System.Windows.Forms.Timer _gameTimer;

        // Coin tracking
        private int _totalCoins;
        private int _collectedCoins;

        // Camera
        private int _cameraX = 0;
        private int _cameraY = 0;
        private const int ViewportWidth = 800;
        private const int ViewportHeight = 600;

        // Exit portal glow animation
        private float _exitGlow = 0f;
        private bool _exitGlowUp = true;
        public GameForm(int level = 1)
        {
            InitializeComponent();
            _currentLevel = level;
            SetupForm();
            InitGame();
            SetupTimer();
        }
        private void SetupForm()
        {
            this.Text = "GlitchMaze";
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.ClientSize = new Size(ViewportWidth, ViewportHeight + 80); // 80 for HUD
            this.KeyDown += OnKeyDown;
            this.KeyUp += OnKeyUp;
        }

        private void InitGame()
        {
            _map = new MapLoader(_currentLevel); // ← passes level number

            var start = _map.GetPlayerStart();
            _player = new Player(start.col, start.row);

            // Level 2 has more enemies and they're faster
            if (_currentLevel == 2)
            {
                _enemies = new List<Enemy>
        {
            new HorizontalEnemy(10, 1,  12, ticksPerStep: 2),
            new HorizontalEnemy(40, 1,  12, ticksPerStep: 2),
            new VerticalEnemy(11,  10,    8, ticksPerStep: 2),
            new VerticalEnemy(61, 10,    8, ticksPerStep: 2),
            new HorizontalEnemy(20, 19, 15, ticksPerStep: 1), // faster
            new VerticalEnemy(41, 15,   10, ticksPerStep: 1), // faster
        };
            }
            else
            {
                _enemies = new List<Enemy>
        {
            new HorizontalEnemy(20, 3,  15, ticksPerStep: 2),
            new VerticalEnemy(25, 17,    8, ticksPerStep: 2),
            new HorizontalEnemy(38, 11, 11, ticksPerStep: 2),
        };
            }

            foreach (var enemy in _enemies)
                enemy.SetMap(_map);

            _coins = _map.LoadCoins();
            _totalCoins = _coins.Count;
            _collectedCoins = 0;

            _gameManager = new GameManager();
            _scoreManager = new ScoreManager(_totalCoins);
            _inputManager = new InputManager();
            _collisionManager = new CollisionManager();
            _hud = new HUD.HUD(3);
            _exitGlow = 0f;
            _exitGlowUp = true;
        }
        private void SetupTimer()
        {
            // Stop and dispose old timer to prevent duplicates on restart
            if (_gameTimer != null)
            {
                _gameTimer.Stop();
                _gameTimer.Dispose();
            }

            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 50; // 20 FPS
            _gameTimer.Tick += GameLoop;
            _gameTimer.Start();
        }

        // ─── GAME LOOP ───────────────────────────────────────────
        private void GameLoop(object sender, EventArgs e)
        {
            HandleInput();

            // Check collision immediately after player moves
            // This prevents player from passing through an enemy
            CheckEnemyCollision();

            UpdateCamera();
            AnimateExitGlow();

            foreach (var enemy in _enemies)
            {
                enemy.Move();
            }

            // Check again after enemies move
            // This catches enemy moving into player
            CheckEnemyCollision();

            CheckCoinCollection();
            CheckExit();
            CheckGameOver();

            this.Invalidate();
        }


        // ─── INPUT ───────────────────────────────────────────────
        private void HandleInput()
        {
            // Use InputManager for movement delta — shows composition
            int dx = _inputManager.DeltaX;
            int dy = _inputManager.DeltaY;

            if (dx != 0 || dy != 0)
            {
                int nx = _player.X + dx;
                int ny = _player.Y + dy;
                if (_map.IsWalkable(nx, ny))
                {
                    _player.X = nx;
                    _player.Y = ny;
                }
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            _inputManager.KeyDown(e.KeyCode);
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            _inputManager.KeyUp(e.KeyCode);
        }

        // ─── COLLISION ───────────────────────────────────────────
        private void CheckEnemyCollision()
        {
            // Use CollisionManager to check for enemy collision
            var hit = _collisionManager.GetCollidingEnemy(_player, _enemies);
            if (hit != null)
            {
                _player.LoseLife();
                _gameManager.LoseLife();
                var start = _map.GetPlayerStart();
                _player.X = start.col;
                _player.Y = start.row;
                SoundManager.PlayOuch();
            }
        }

        private void CheckCoinCollection()
        {
            // Use CollisionManager to check for coin pickup
            var coin = _collisionManager.GetCollectedCoin(_player, _coins);
            if (coin != null)
            {
                coin.Collect();
                _map.ClearCoin(coin.X, coin.Y);
                _scoreManager.AddPoints(10);
                _collectedCoins++;
                SoundManager.PlayCoin();
            }
        }

        private void CheckExit()
        {
            var exit = _map.GetExitPosition();
            if (_player.X == exit.col && _player.Y == exit.row)
            {
                if (_collectedCoins == _totalCoins)
                {
                    _gameTimer.Stop();
                    SoundManager.PlayWin(); // Bug fix: was PlayHit(), now correctly PlayWin()
                    ShowWinScreen();
                }
            }
        }

        private void CheckGameOver()
        {
            if (_gameManager.Lives <= 0)
            {
                _gameTimer.Stop();
                SoundManager.PlayLose();
                ShowLoseScreen();
            }
        }

        // ─── SCREENS ─────────────────────────────────────────────
        private void ShowWinScreen()
        {
            var result = new WinForm(_scoreManager.Score).ShowDialog();
            HandlePostGame(result);
        }

        private void ShowLoseScreen()
        {
            var result = new LoseForm(_scoreManager.Score).ShowDialog();
            HandlePostGame(result);
        }

        private void HandlePostGame(DialogResult result)
        {
            if (result == DialogResult.Retry)
            {
                _inputManager.Reset();
                InitGame();
                SetupTimer();
            }
            else
            {
                this.Close();
            }
        }
        // ─── ANIMATION ───────────────────────────────────────────
        private void AnimateExitGlow()
        {
            _exitGlow += _exitGlowUp ? 0.05f : -0.05f;
            if (_exitGlow >= 1f) _exitGlowUp = false;
            if (_exitGlow <= 0f) _exitGlowUp = true;
        }

        // ─── DRAWING ─────────────────────────────────────────────
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int hudHeight = 80;

            // Draw HUD at the top
            _hud.Draw(g, _gameManager.Lives, _scoreManager.Score,
                _totalCoins, _collectedCoins);

            // Draw exit compass arrow — points player toward the gate
            var exitPos = _map.GetExitPosition();
            bool exitUnlocked = (_collectedCoins == _totalCoins);
            _hud.DrawExitArrow(g, _player.X, _player.Y, exitPos.col, exitPos.row, exitUnlocked);

            // Clip drawing to below HUD
            g.SetClip(new Rectangle(0, hudHeight, ViewportWidth, ViewportHeight));

            // Translate by HUD offset and camera
            g.TranslateTransform(-_cameraX, hudHeight - _cameraY);

            DrawMap(g);

            foreach (var coin in _coins)
                coin.Draw(g);

            foreach (var enemy in _enemies)
                enemy.Draw(g);

            _player.Draw(g);

            g.ResetTransform();
            g.ResetClip();
        }

        private void DrawMap(Graphics g)
        {
            int ts = MapLoader.TileSize;
            string[] mapData = _map.MapData;

            bool exitUnlocked = (_collectedCoins == _totalCoins);
            var exit = _map.GetExitPosition();

            for (int row = 0; row < _map.Rows; row++)
            {
                for (int col = 0; col < mapData[row].Length; col++)
                {
                    char c = mapData[row][col];
                    int px = col * ts;
                    int py = row * ts;

                    if (c == '#')
                    {
                        // Dark navy wall fill
                        g.FillRectangle(new SolidBrush(Color.FromArgb(12, 20, 60)), px, py, ts, ts);
                        // Neon blue wall border
                        g.DrawRectangle(new Pen(Color.FromArgb(50, 80, 200), 1f), px, py, ts, ts);
                        // Top highlight edge for depth
                        g.DrawLine(new Pen(Color.FromArgb(80, 120, 255), 1f),
                            px, py, px + ts, py);
                    }
                    else
                    {
                        // Dark walkable path
                        g.FillRectangle(new SolidBrush(Color.FromArgb(8, 8, 18)), px, py, ts, ts);
                    }

                    // Draw exit portal
                    if (c == 'X')
                    {
                        DrawExitPortal(g, px, py, ts, exitUnlocked);
                    }
                }
            }
        }

        private void DrawExitPortal(Graphics g, int px, int py, int ts, bool unlocked)
        {
            if (unlocked)
            {
                // Unlocked: bright glowing teal portal
                int glowAlpha = (int)(80 + _exitGlow * 120);
                g.FillEllipse(new SolidBrush(Color.FromArgb(glowAlpha, 0, 255, 180)),
                    px - 4, py - 4, ts + 8, ts + 8);
                g.FillRectangle(new SolidBrush(Color.FromArgb(0, 200, 140)), px, py, ts, ts);
                using (var pen = new Pen(Color.FromArgb(0, 255, 180), 2f))
                    g.DrawRectangle(pen, px, py, ts, ts);
                using (var f = new Font("Courier New", 6, FontStyle.Bold))
                    g.DrawString("EXIT", f, Brushes.White, px + 2, py + 8);
            }
            else
            {
                // Locked: dim reddish tint, not yet accessible
                g.FillRectangle(new SolidBrush(Color.FromArgb(60, 40, 0)), px, py, ts, ts);
                using (var pen = new Pen(Color.FromArgb(120, 60, 0), 1.5f))
                    g.DrawRectangle(pen, px, py, ts, ts);
                using (var f = new Font("Courier New", 5, FontStyle.Bold))
                    g.DrawString("LOCK", f, new SolidBrush(Color.FromArgb(160, 80, 0)), px + 2, py + 8);
            }
        }

        private void UpdateCamera()
        {
            int ts = MapLoader.TileSize;

            _cameraX = _player.X * ts - ViewportWidth / 2;
            _cameraY = _player.Y * ts - ViewportHeight / 2;

            int mapPixelWidth = _map.Cols * ts;
            int mapPixelHeight = _map.Rows * ts;

            _cameraX = Math.Max(0, Math.Min(_cameraX, mapPixelWidth - ViewportWidth));
            _cameraY = Math.Max(0, Math.Min(_cameraY, mapPixelHeight - ViewportHeight));
        }

        private void GameForm_Load(object sender, EventArgs e) { }      
    }
}
