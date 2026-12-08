using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Menu : Form
    {
        private Size originalsize;
        private readonly Dictionary<Control, Rectangle> controlBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, Font> controlFonts = new Dictionary<Control, Font>();
        public Menu()
        {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e)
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

        private void LoadSettings(object sender, EventArgs e)
        {
            Settings settings = new Settings();
            settings.Show();
            this.Hide();
        }

        private void ExitGame(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void StartGame(object sender, EventArgs e)
        {
            Startgamescreen startGameScreen = new Startgamescreen();
            startGameScreen.Show();
            this.Hide();
        }

        private void Menu_Resize(object sender, EventArgs e) // Kontrola zmianą wielkości okna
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

                control.Font = new Font(
                    originalFont.FontFamily,
                    Math.Max(1f, originalFont.Size * fontRatio),
                    originalFont.Style,
                    originalFont.Unit
                );
            }
        }
    }
}