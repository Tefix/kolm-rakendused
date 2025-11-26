using System;
using System.Drawing;
using System.Windows.Forms;

namespace Juhendid
{
    public partial class MathQuiz : Form
    {
        Random randomizer = new Random();
        
        int addend1;
        int addend2;
        int minuend;
        int subtrahend;
        int multiplicand;
        int multiplier;
        int dividend;
        int divisor;
        
        int timeLeft;
        string difficulty;
        int maxTime;
        int score = 0;
        Label scoreLabel;

        public MathQuiz(string difficultyLevel = "Medium")
        {
            InitializeComponent();
            difficulty = difficultyLevel;
            
            // Устанавливаем время в зависимости от сложности
            switch (difficulty)
            {
                case "Easy":
                    maxTime = 60;
                    break;
                case "Medium":
                    maxTime = 30;
                    break;
                case "Hard":
                    maxTime = 20;
                    break;
                default:
                    maxTime = 30;
                    break;
            }

            // Подписываемся на события изменения значений для мгновенной проверки
            sum.ValueChanged += CheckAnswerInstant;
            difference.ValueChanged += CheckAnswerInstant;
            product.ValueChanged += CheckAnswerInstant;
            quotient.ValueChanged += CheckAnswerInstant;
            
            // Добавляем счетчик очков
            scoreLabel = new Label();
            scoreLabel.Text = "Skoor: 0";
            scoreLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            scoreLabel.ForeColor = Color.White;
            scoreLabel.BackColor = Color.FromArgb(45, 45, 48);
            scoreLabel.AutoSize = true;
            scoreLabel.Location = new Point(20, 20);
            this.Controls.Add(scoreLabel);
        }

        // Метод для мгновенной визуальной проверки ответа
        private void CheckAnswerInstant(object sender, EventArgs e)
        {
            NumericUpDown senderBox = sender as NumericUpDown;
            bool isCorrect = false;

            if (senderBox == sum && addend1 + addend2 == sum.Value) isCorrect = true;
            else if (senderBox == difference && minuend - subtrahend == difference.Value) isCorrect = true;
            else if (senderBox == product && multiplicand * multiplier == product.Value) isCorrect = true;
            else if (senderBox == quotient && dividend / divisor == quotient.Value) isCorrect = true;

            if (isCorrect && senderBox.BackColor != Color.LightGreen)
            {
                senderBox.BackColor = Color.LightGreen;
                
                // Начисляем очки за каждый правильный ответ
                int points = difficulty == "Easy" ? 5 : difficulty == "Medium" ? 10 : 15;
                score += points;
                scoreLabel.Text = "Skoor: " + score;
                
                // Звук за правильный ответ
                System.Media.SystemSounds.Asterisk.Play();
            }
            else if (!isCorrect)
            {
                senderBox.BackColor = Color.White;
            }
        }

        public void StartTheQuiz()
        {
            // Настройка диапазонов чисел в зависимости от сложности
            int addRange, subRange, multRange, divRange;
            
            switch (difficulty)
            {
                case "Easy":
                    addRange = 21;      // 0-20
                    subRange = 31;      // 1-30
                    multRange = 6;      // 2-5
                    divRange = 6;       // 2-5
                    break;
                case "Medium":
                    addRange = 51;      // 0-50
                    subRange = 101;     // 1-100
                    multRange = 11;     // 2-10
                    divRange = 11;      // 2-10
                    break;
                case "Hard":
                    addRange = 101;     // 0-100
                    subRange = 201;     // 1-200
                    multRange = 16;     // 2-15
                    divRange = 16;      // 2-15
                    break;
                default:
                    addRange = 51;
                    subRange = 101;
                    multRange = 11;
                    divRange = 11;
                    break;
            }

            addend1 = randomizer.Next(addRange);
            addend2 = randomizer.Next(addRange);
            plusLeftLabel.Text = addend1.ToString();
            plusRightLabel.Text = addend2.ToString();
            sum.Value = 0;

            minuend = randomizer.Next(1, subRange);
            subtrahend = randomizer.Next(1, minuend);
            minusLeftLabel.Text = minuend.ToString();
            minusRightLabel.Text = subtrahend.ToString();
            difference.Value = 0;

            multiplicand = randomizer.Next(2, multRange);
            multiplier = randomizer.Next(2, multRange);
            timesLeftLabel.Text = multiplicand.ToString();
            timesRightLabel.Text = multiplier.ToString();
            product.Value = 0;

            dividend = randomizer.Next(2, divRange);
            divisor = randomizer.Next(2, divRange);
            dividend = dividend * divisor; // гарантируем деление без остатка
            dividedLeftLabel.Text = dividend.ToString();
            dividedRightLabel.Text = divisor.ToString();
            quotient.Value = 0;

            // Сбрасываем цвета полей при новой игре
            sum.BackColor = Color.White;
            difference.BackColor = Color.White;
            product.BackColor = Color.White;
            quotient.BackColor = Color.White;

            timeLeft = maxTime;
            timeLabel.Text = maxTime + " sekundit";
            timer1.Start();
        }

        private bool CheckTheAnswer()
        {
            if ((addend1 + addend2 == sum.Value)
                && (minuend - subtrahend == difference.Value)
                && (multiplicand * multiplier == product.Value)
                && (dividend / divisor == quotient.Value))
                return true;
            else
                return false;
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            score = 0;
            scoreLabel.Text = "Skoor: 0";
            timeLabel.ForeColor = Color.Black;
            StartTheQuiz();
            startButton.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (CheckTheAnswer())
            {
                // Звук за решение всех задач
                System.Media.SystemSounds.Exclamation.Play();
                
                // Генерируем новые задачи
                GenerateNewProblems();
            }
            
            if (timeLeft > 0)
            {
                timeLeft = timeLeft - 1;
                timeLabel.Text = timeLeft + " sekundit";
                
                // Меняем цвет таймера при малом времени
                if (timeLeft <= 10)
                    timeLabel.ForeColor = Color.Red;
                else if (timeLeft <= 20)
                    timeLabel.ForeColor = Color.Orange;
            }
            else
            {
                timer1.Stop();
                // Звук окончания игры
                System.Media.SystemSounds.Hand.Play();
                timeLabel.Text = "Aeg lõppes!";
                
                string resultMessage = $"Mäng lõppes!\nSinu skoor: {score} punkti";
                if (score >= 100) resultMessage += "\n🏆 Suurepärane tulemus!";
                else if (score >= 50) resultMessage += "\n👍 Hea tulemus!";
                
                MessageBox.Show(resultMessage, "Tulemused");
                startButton.Enabled = true;
            }
        }
        
        private void GenerateNewProblems()
        {
            // Настройка диапазонов чисел в зависимости от сложности
            int addRange, subRange, multRange, divRange;
            
            switch (difficulty)
            {
                case "Easy":
                    addRange = 21;
                    subRange = 31;
                    multRange = 6;
                    divRange = 6;
                    break;
                case "Medium":
                    addRange = 51;
                    subRange = 101;
                    multRange = 11;
                    divRange = 11;
                    break;
                case "Hard":
                    addRange = 101;
                    subRange = 201;
                    multRange = 16;
                    divRange = 16;
                    break;
                default:
                    addRange = 51;
                    subRange = 101;
                    multRange = 11;
                    divRange = 11;
                    break;
            }

            addend1 = randomizer.Next(addRange);
            addend2 = randomizer.Next(addRange);
            plusLeftLabel.Text = addend1.ToString();
            plusRightLabel.Text = addend2.ToString();
            sum.Value = 0;

            minuend = randomizer.Next(1, subRange);
            subtrahend = randomizer.Next(1, minuend);
            minusLeftLabel.Text = minuend.ToString();
            minusRightLabel.Text = subtrahend.ToString();
            difference.Value = 0;

            multiplicand = randomizer.Next(2, multRange);
            multiplier = randomizer.Next(2, multRange);
            timesLeftLabel.Text = multiplicand.ToString();
            timesRightLabel.Text = multiplier.ToString();
            product.Value = 0;

            dividend = randomizer.Next(2, divRange);
            divisor = randomizer.Next(2, divRange);
            dividend = dividend * divisor;
            dividedLeftLabel.Text = dividend.ToString();
            dividedRightLabel.Text = divisor.ToString();
            quotient.Value = 0;

            // Сбрасываем цвета полей
            sum.BackColor = Color.White;
            difference.BackColor = Color.White;
            product.BackColor = Color.White;
            quotient.BackColor = Color.White;
        }

        private void answer_Enter(object sender, EventArgs e)
        {
            NumericUpDown answerBox = sender as NumericUpDown;
            if (answerBox != null)
            {
                int lengthOfAnswer = answerBox.Value.ToString().Length;
                answerBox.Select(0, lengthOfAnswer);
            }
        }
    }
}