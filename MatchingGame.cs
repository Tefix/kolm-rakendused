using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Juhendid
{
    public partial class MatchingGame : Form
    {
        Random random = new Random();
    
        List<string> icons;
        string difficulty;
        int hideTimeMs;
        int gridRows;
        int gridColumns;

        Label firstClicked = null;
        Label secondClicked = null;

        // Счетчик попыток и очков
        int tries = 0;
        int score = 0;
        Label scoreLabel;

        public MatchingGame(string difficultyLevel = "Medium")
        {
            InitializeComponent();
            difficulty = difficultyLevel;
        
            // Настройка иконок и таймера в зависимости от сложности
            switch (difficulty)
            {
                case "Easy":
                    icons = new List<string>()
                    {
                        "!", "!", "N", "N", ",", ",", "k", "k",
                        "b", "b", "v", "v"
                    };
                    hideTimeMs = 1000; 
                    gridRows = 3;
                    gridColumns = 4;
                    break;
                case "Medium":
                    icons = new List<string>()
                    {
                        "!", "!", "N", "N", ",", ",", "k", "k",
                        "b", "b", "v", "v", "w", "w", "z", "z"
                    };
                    hideTimeMs = 750; 
                    gridRows = 4;
                    gridColumns = 4;
                    break;
                case "Hard":
                    icons = new List<string>()
                    {
                        "!", "!", "N", "N", ",", ",", "k", "k",
                        "b", "b", "v", "v", "w", "w", "z", "z",
                        "X", "X", "Y", "Y"
                    };
                    hideTimeMs = 500; 
                    gridRows = 4;
                    gridColumns = 5;
                    break;
                default:
                    icons = new List<string>()
                    {
                        "!", "!", "N", "N", ",", ",", "k", "k",
                        "b", "b", "v", "v", "w", "w", "z", "z"
                    };
                    hideTimeMs = 750;
                    gridRows = 4;
                    gridColumns = 4;
                    break;
            }
        
            timer1.Interval = hideTimeMs;
            
            // Добавляем счетчик очков
            scoreLabel = new Label();
            scoreLabel.Text = "Skoor: 0";
            scoreLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            scoreLabel.ForeColor = Color.DarkBlue;
            scoreLabel.BackColor = Color.LightYellow;
            scoreLabel.AutoSize = true;
            scoreLabel.Location = new Point(10, 10);
            scoreLabel.Padding = new Padding(5);
            this.Controls.Add(scoreLabel);
            scoreLabel.BringToFront();
            
            // Добавляем отступ для игровой сетки
            tableLayoutPanel1.Location = new Point(tableLayoutPanel1.Location.X, 50);
            tableLayoutPanel1.Height = this.Height - 100;
            
            SetupGrid();
            AssignIconsToSquares();
        }

        private void SetupGrid()
        {
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.ColumnStyles.Clear();
        
            tableLayoutPanel1.RowCount = gridRows;
            tableLayoutPanel1.ColumnCount = gridColumns;
        
            // Настройка колонок
            for (int i = 0; i < gridColumns; i++)
            {
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / gridColumns));
            }
        
            // Настройка строк
            for (int i = 0; i < gridRows; i++)
            {
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / gridRows));
            }
        
            // Создание меток (Label) для сетки
            for (int row = 0; row < gridRows; row++)
            {
                for (int col = 0; col < gridColumns; col++)
                {
                    Label label = new Label();
                    label.BackColor = Color.CornflowerBlue;
                    label.AutoSize = false;
                    label.Dock = DockStyle.Fill;
                    label.Font = new Font("Webdings", 72F, FontStyle.Bold);
                    label.ForeColor = Color.CornflowerBlue;
                    label.TextAlign = ContentAlignment.MiddleCenter;
                    label.Click += label_Click; // Подписка на клик
                
                    tableLayoutPanel1.Controls.Add(label, col, row);
                }
            }
        }

        private void AssignIconsToSquares()
        {
            // Сбрасываем счетчики при старте
            tries = 0;
            score = 0;
            scoreLabel.Text = "Skoor: 0";

            foreach (Control control in tableLayoutPanel1.Controls)
            {
                Label iconLabel = control as Label;
                if (iconLabel != null)
                {
                    int randomNumber = random.Next(icons.Count);
                    iconLabel.Text = icons[randomNumber];
                    iconLabel.ForeColor = iconLabel.BackColor; // Скрываем иконку
                    icons.RemoveAt(randomNumber);
                }
            }
        }

        private void label_Click(object sender, EventArgs e)
        {
            // Если таймер запущен (показываем пару, которая не совпала), игнорируем клики
            if (timer1.Enabled == true)
                return;

            Label clickedLabel = sender as Label;

            if (clickedLabel != null)
            {
                // Если кликнули по уже открытой (черной) иконке, игнорируем
                if (clickedLabel.ForeColor == Color.Black)
                    return;

                // Первый клик в паре
                if (firstClicked == null)
                {
                    firstClicked = clickedLabel;
                    firstClicked.ForeColor = Color.Black;
                    return;
                }

                // Второй клик в паре
                secondClicked = clickedLabel;
                secondClicked.ForeColor = Color.Black;
                
                // Увеличиваем счетчик попыток (только после второго клика)
                tries++;
                this.Text = $"Matching Game - Käigud: {tries} | Skoor: {score}";

                // Проверка на совпадение
                if (firstClicked.Text == secondClicked.Text)
                {
                    // Совпали! Меняем фон на зеленый
                    firstClicked.BackColor = Color.LightGreen;
                    secondClicked.BackColor = Color.LightGreen;
                    
                    // Начисляем очки за найденную пару
                    int points = difficulty == "Easy" ? 10 : difficulty == "Medium" ? 15 : 20;
                    score += points;
                    scoreLabel.Text = "Skoor: " + score;
                    this.Text = $"Matching Game - Käigud: {tries} | Skoor: {score}";
                    
                    // Звук успеха
                    System.Media.SystemSounds.Asterisk.Play();
                    
                    firstClicked = null;
                    secondClicked = null;
                    
                    // Проверяем, выиграл ли игрок
                    CheckForWinner();
                    return;
                }

                // Если не совпали, запускаем таймер, чтобы скрыть их через короткое время
                timer1.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            // Скрываем иконки (цвет текста = цвету фона)
            firstClicked.ForeColor = firstClicked.BackColor;
            secondClicked.ForeColor = secondClicked.BackColor;

            firstClicked = null;
            secondClicked = null;
        }

        private void CheckForWinner()
        {
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                Label iconLabel = control as Label;

                if (iconLabel != null)
                {
                    // Если хоть одна иконка скрыта (цвет текста == цвету фона), игра не закончена
                    if (iconLabel.ForeColor == iconLabel.BackColor)
                        return;
                }
            }

            // Победа!
            string rating = score >= 150 ? "🏆 Suurepärane!" : score >= 100 ? "👍 Hea tulemus!" : "💪 Proovi veel!";
            MessageBox.Show($"Õnnitleme! Leidsid kõik paarid!\nKäigud: {tries}\nSkoor: {score} punkti\n{rating}", "Võit!");
            Close();
        }
    }
}