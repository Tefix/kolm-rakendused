using System;
using System.Drawing;
using System.Windows.Forms;

namespace Juhendid
{
    public partial class Form1 : Form
    {

        

        public Form1()
        {
            InitializeComponent();

            this.Text = "Pildivaatur";
            this.Width = 800;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 45, 48);

            panel1.Width = 800;
            panel1.Height = 600;
            panel1.Location = new Point(0, 0);
            panel1.BackColor = Color.FromArgb(37, 37, 38);
            pictureBox1.Location = new Point(20, 20);
            pictureBox1.Size = new Size(760, 420);
            pictureBox1.BorderStyle = BorderStyle.None;
            pictureBox1.BackColor = Color.FromArgb(60, 60, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            panel1.Controls.Add(pictureBox1);


            checkBox1.Text = "Venita pilti";
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(30, 460);
            checkBox1.ForeColor = Color.White;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            panel1.Controls.Add(checkBox1);


            showBtn.Text = "Ava";
            showBtn.Size = new Size(120, 45);
            showBtn.Location = new Point(30, 500);
            showBtn.BackColor = Color.FromArgb(0, 122, 204);
            showBtn.ForeColor = Color.White;
            showBtn.FlatStyle = FlatStyle.Flat;
            showBtn.FlatAppearance.BorderSize = 0;
            showBtn.Click += showBtn_Click;
            panel1.Controls.Add(showBtn);


            clearBtn.Text = "Tühjenda";
            clearBtn.Size = new Size(120, 45);
            clearBtn.Location = new Point(170, 500);
            clearBtn.BackColor = Color.FromArgb(204, 78, 92);
            clearBtn.ForeColor = Color.White;
            clearBtn.FlatStyle = FlatStyle.Flat;
            clearBtn.FlatAppearance.BorderSize = 0;
            clearBtn.Click += clearBtn_Click;
            panel1.Controls.Add(clearBtn);


            backgroundBtn.Text = "Taust";
            backgroundBtn.Size = new Size(120, 45);
            backgroundBtn.Location = new Point(310, 500);
            backgroundBtn.BackColor = Color.FromArgb(106, 153, 85);
            backgroundBtn.ForeColor = Color.White;
            backgroundBtn.FlatStyle = FlatStyle.Flat;
            backgroundBtn.FlatAppearance.BorderSize = 0;
            backgroundBtn.Click += backgroundBtn_Click;
            panel1.Controls.Add(backgroundBtn);


            flipHBtn.Text = "↔ Horis.";
            flipHBtn.Size = new Size(120, 45);
            flipHBtn.Location = new Point(450, 500);
            flipHBtn.BackColor = Color.FromArgb(156, 117, 95);
            flipHBtn.ForeColor = Color.White;
            flipHBtn.FlatStyle = FlatStyle.Flat;
            flipHBtn.FlatAppearance.BorderSize = 0;
            flipHBtn.Click += flipHBtn_Click;
            panel1.Controls.Add(flipHBtn);


            
            closeBtn.Text = "Sulge";
            closeBtn.Size = new Size(120, 45);
            closeBtn.Location = new Point(590, 500);
            closeBtn.BackColor = Color.FromArgb(68, 68, 68);
            closeBtn.ForeColor = Color.White;
            closeBtn.FlatStyle = FlatStyle.Flat;
            closeBtn.FlatAppearance.BorderSize = 0;
            closeBtn.Click += closeBtn_Click;
            panel1.Controls.Add(closeBtn);

            golemBtn.Text = "Golem";
            golemBtn.Size = new Size(60, 45);
            golemBtn.Location = new Point(720, 500);
            golemBtn.BackColor = Color.FromArgb(138, 43, 226);
            golemBtn.ForeColor = Color.White;
            golemBtn.FlatStyle = FlatStyle.Flat;
            golemBtn.FlatAppearance.BorderSize = 0;
            golemBtn.Click += golemBtn_Click;
            panel1.Controls.Add(golemBtn);
            
            
            openFileDialog1.Title = "Valige pildifail";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";

            
        }
        

        private void showBtn_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Viga pildi laadimisel: {ex.Message}", "Viga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void clearBtn_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
        }
        
        private void backgroundBtn_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                panel1.BackColor = colorDialog1.Color;
            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
            }
        }
        private void flipHBtn_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.RotateFlip(RotateFlipType.RotateNoneFlipX);
                pictureBox1.Invalidate();
            }
        }

        private void flipVBtn_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.RotateFlip(RotateFlipType.RotateNoneFlipY);
                pictureBox1.Invalidate();
            }
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void golemBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string imagePath = @"C:\Users\ihave\RiderProjects\WinFormsApp3\WinFormsApp3\golem.jpg";
                
                if (System.IO.File.Exists(imagePath))
                {
                    pictureBox1.Image = Image.FromFile(imagePath);
                }
                else
                {
                    MessageBox.Show($"Faili golem.jpg ei leitud teelt: {imagePath}", "Viga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Viga pildi laadimisel: {ex.Message}", "Viga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
    }
}
