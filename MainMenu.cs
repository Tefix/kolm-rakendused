using System;
using System.Drawing;
using System.Windows.Forms;

namespace Juhendid
{
    public partial class MainMenu : Form
    {
        Button pictureViewerBtn;
        Button mathQuizBtn;
        Button matchingGameBtn;
        Label titleLabel;

        public MainMenu()
        {
            InitializeComponent();
            
            this.Text = "Peamenüü";
            this.Width = 400;
            this.Height = 400;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            titleLabel = new Label();
            titleLabel.Text = "Valige rakendus";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(80, 50);
            Controls.Add(titleLabel);

            pictureViewerBtn = new Button();
            pictureViewerBtn.Text = "Pildivaatur";
            pictureViewerBtn.Size = new Size(200, 60);
            pictureViewerBtn.Location = new Point(100, 100);
            pictureViewerBtn.BackColor = Color.FromArgb(0, 122, 204);
            pictureViewerBtn.ForeColor = Color.White;
            pictureViewerBtn.FlatStyle = FlatStyle.Flat;
            pictureViewerBtn.FlatAppearance.BorderSize = 0;
            pictureViewerBtn.Font = new Font("Arial", 12, FontStyle.Bold);
            pictureViewerBtn.Click += PictureViewerBtn_Click;
            Controls.Add(pictureViewerBtn);

            mathQuizBtn = new Button();
            mathQuizBtn.Text = "Matemaatika viktoriin";
            mathQuizBtn.Size = new Size(200, 60);
            mathQuizBtn.Location = new Point(100, 170);
            mathQuizBtn.BackColor = Color.FromArgb(106, 153, 85);
            mathQuizBtn.ForeColor = Color.White;
            mathQuizBtn.FlatStyle = FlatStyle.Flat;
            mathQuizBtn.FlatAppearance.BorderSize = 0;
            mathQuizBtn.Font = new Font("Arial", 12, FontStyle.Bold);
            mathQuizBtn.Click += MathQuizBtn_Click;
            Controls.Add(mathQuizBtn);

            matchingGameBtn = new Button();
            matchingGameBtn.Text = "Sobivusmäng";
            matchingGameBtn.Size = new Size(200, 60);
            matchingGameBtn.Location = new Point(100, 240);
            matchingGameBtn.BackColor = Color.FromArgb(204, 78, 92);
            matchingGameBtn.ForeColor = Color.White;
            matchingGameBtn.FlatStyle = FlatStyle.Flat;
            matchingGameBtn.FlatAppearance.BorderSize = 0;
            matchingGameBtn.Font = new Font("Arial", 12, FontStyle.Bold);
            matchingGameBtn.Click += MatchingGameBtn_Click;
            Controls.Add(matchingGameBtn);
        }

        private void PictureViewerBtn_Click(object sender, EventArgs e)
        {
            Form1 pictureViewer = new Form1();
            this.Hide();
            pictureViewer.ShowDialog();
            this.Show();
        }

        private void MathQuizBtn_Click(object sender, EventArgs e)
        {
            string difficulty = ShowDifficultyDialog("Matemaatika viktoriin");
            if (difficulty != null)
            {
                MathQuiz mathQuiz = new MathQuiz(difficulty);
                this.Hide();
                mathQuiz.ShowDialog();
                this.Show();
            }
        }

        private void MatchingGameBtn_Click(object sender, EventArgs e)
        {
            string difficulty = ShowDifficultyDialog("Sobivusmäng");
            if (difficulty != null)
            {
                MatchingGame matchingGame = new MatchingGame(difficulty);
                this.Hide();
                matchingGame.ShowDialog();
                this.Show();
            }
        }

        private string ShowDifficultyDialog(string gameName)
        {
            Form difficultyForm = new Form();
            difficultyForm.Text = "Vali raskusaste";
            difficultyForm.Width = 350;
            difficultyForm.Height = 280;
            difficultyForm.StartPosition = FormStartPosition.CenterParent;
            difficultyForm.BackColor = Color.FromArgb(45, 45, 48);
            difficultyForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            difficultyForm.MaximizeBox = false;
            difficultyForm.MinimizeBox = false;

            Label titleLabel = new Label();
            titleLabel.Text = gameName + "\nVali raskusaste:";
            titleLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.AutoSize = false;
            titleLabel.Size = new Size(300, 60);
            titleLabel.Location = new Point(25, 20);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            difficultyForm.Controls.Add(titleLabel);

            string selectedDifficulty = null;

            Button easyBtn = new Button();
            easyBtn.Text = "Kerge";
            easyBtn.Size = new Size(280, 45);
            easyBtn.Location = new Point(30, 90);
            easyBtn.BackColor = Color.FromArgb(106, 153, 85);
            easyBtn.ForeColor = Color.White;
            easyBtn.FlatStyle = FlatStyle.Flat;
            easyBtn.FlatAppearance.BorderSize = 0;
            easyBtn.Font = new Font("Arial", 11, FontStyle.Bold);
            easyBtn.Click += (s, ev) => { selectedDifficulty = "Easy"; difficultyForm.Close(); };
            difficultyForm.Controls.Add(easyBtn);

            Button mediumBtn = new Button();
            mediumBtn.Text = "Keskmine";
            mediumBtn.Size = new Size(280, 45);
            mediumBtn.Location = new Point(30, 145);
            mediumBtn.BackColor = Color.FromArgb(0, 122, 204);
            mediumBtn.ForeColor = Color.White;
            mediumBtn.FlatStyle = FlatStyle.Flat;
            mediumBtn.FlatAppearance.BorderSize = 0;
            mediumBtn.Font = new Font("Arial", 11, FontStyle.Bold);
            mediumBtn.Click += (s, ev) => { selectedDifficulty = "Medium"; difficultyForm.Close(); };
            difficultyForm.Controls.Add(mediumBtn);

            Button hardBtn = new Button();
            hardBtn.Text = "Raske";
            hardBtn.Size = new Size(280, 45);
            hardBtn.Location = new Point(30, 200);
            hardBtn.BackColor = Color.FromArgb(204, 78, 92);
            hardBtn.ForeColor = Color.White;
            hardBtn.FlatStyle = FlatStyle.Flat;
            hardBtn.FlatAppearance.BorderSize = 0;
            hardBtn.Font = new Font("Arial", 11, FontStyle.Bold);
            hardBtn.Click += (s, ev) => { selectedDifficulty = "Hard"; difficultyForm.Close(); };
            difficultyForm.Controls.Add(hardBtn);

            difficultyForm.ShowDialog();
            return selectedDifficulty;
        }
    }
}
