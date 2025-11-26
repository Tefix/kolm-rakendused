namespace Juhendid;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.panel1 = new System.Windows.Forms.Panel();
        this.pictureBox1 = new System.Windows.Forms.PictureBox();
        this.checkBox1 = new System.Windows.Forms.CheckBox();
        this.showBtn = new System.Windows.Forms.Button();
        this.clearBtn = new System.Windows.Forms.Button();
        this.backgroundBtn = new System.Windows.Forms.Button();
        this.flipHBtn = new System.Windows.Forms.Button();
        this.flipVBtn = new System.Windows.Forms.Button();
        this.closeBtn = new System.Windows.Forms.Button();
        this.golemBtn = new System.Windows.Forms.Button();
        this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
        this.colorDialog1 = new System.Windows.Forms.ColorDialog();
        this.panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
        this.SuspendLayout();
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
        this.ClientSize = new System.Drawing.Size(800, 600);
        this.Controls.Add(this.panel1);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Picture Viewer";
        this.panel1.ResumeLayout(false);
        this.panel1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.PictureBox pictureBox1;
    private System.Windows.Forms.CheckBox checkBox1;
    private System.Windows.Forms.Button showBtn;
    private System.Windows.Forms.Button clearBtn;
    private System.Windows.Forms.Button backgroundBtn;
    private System.Windows.Forms.Button flipHBtn;
    private System.Windows.Forms.Button flipVBtn;
    private System.Windows.Forms.Button closeBtn;
    private System.Windows.Forms.Button golemBtn;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
    private System.Windows.Forms.ColorDialog colorDialog1;
}