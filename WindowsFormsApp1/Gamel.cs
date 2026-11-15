using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class GameScreen : Form
    {
        private Button button1;
        private Size originalsize;
        private readonly Dictionary<Control, Rectangle> controlBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, Font> controlFonts = new Dictionary<Control, Font>();
        public GameScreen()
        {
            InitializeComponent();
        }

        private void GameScreen_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(848, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(109, 47);
            this.button1.TabIndex = 0;
            this.button1.Text = "To Menu";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.To_Menu);
            // 
            // GameScreen
            // 
            this.ClientSize = new System.Drawing.Size(969, 595);
            this.Controls.Add(this.button1);
            this.Name = "GameScreen";
            this.Text = "GameScreen";
            this.Load += new System.EventHandler(this.GameScreen_Load_1);
            this.Resize += new System.EventHandler(this.GameScreen_Resize);
            this.ResumeLayout(false);

        }

        private void GameScreen_Load_1(object sender, EventArgs e)
        {
            originalsize = this.Size;
            foreach (Control control in this.Controls)
            {
                controlBounds[control] = control.Bounds;
                controlFonts[control] = control.Font;
            }

            // Ustawianie rozmiaru okna
            GameSettings.ApplyToWindow(this);
        }

        private void To_Menu(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void GameScreen_Resize(object sender, EventArgs e)
        {
            float xRatio = (float)this.Width / originalsize.Width;
            float yRatio = (float)this.Height / originalsize.Height;
            float fontRatio = Math.Min(xRatio, yRatio);
            foreach (Control control in this.Controls)
            {
                Rectangle originalBounds = controlBounds[control];
                control.SetBounds(
                (int)(originalBounds.X * xRatio),
                (int)(originalBounds.Y * yRatio),
                (int)(originalBounds.Width * xRatio),
                (int)(originalBounds.Height * yRatio)
            );
                Font originalFont = controlFonts[control];
                Font oldFont = control.Font;
                control.Font = new Font(
                    originalFont.FontFamily,
                    Math.Max(1f, originalFont.Size * fontRatio),
                    originalFont.Style,
                    originalFont.Unit
                );
                if (!ReferenceEquals(oldFont, originalFont))
                    oldFont.Dispose();
            }
        }
    }
}
