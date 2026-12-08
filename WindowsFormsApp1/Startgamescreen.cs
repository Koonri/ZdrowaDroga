using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Startgamescreen : Form
    {
        private Size originalsize;
        private readonly Dictionary<Control, Rectangle> controlBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, Font> controlFonts = new Dictionary<Control, Font>();
        private const double MinWeight = 50;
        private const double MaxWeight = 300;
        private bool startApplied = false;
        private bool goalApplied = false;
        
        
        public Startgamescreen()
        {
            InitializeComponent();
        }
        private void Startgamescreen_Load(object sender, EventArgs e)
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
        
        
        private bool TryParseWeight(TextBox box, out double value)
        {
            string text = box.Text.Trim().Replace(',', '.');
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private bool ReadValidWeight(TextBox box, out double value)
        {
            if (!TryParseWeight(box, out value) || value < MinWeight || value > MaxWeight)
            {
                MessageBox.Show("Enter a weight between " + MinWeight + " and " + MaxWeight + " kg", "Invalid weight");
                return false;
            }
            return true;
        }

        private bool CheckOrder(double start, double goal)
        {
            if (goal >= start)
            {
                MessageBox.Show("Your final weight must be lower than your starting weight.", "Invalid weights");
                return false;
            }
            return true;
        }

        private void Startgamescreen_Resize(object sender, EventArgs e) // Kontrola zmianą wielkości okna
        {
            if (originalsize.Width == 0 || controlBounds.Count == 0 || this.WindowState == FormWindowState.Minimized)
                return;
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
        

        private void Button1_Apply(object sender, EventArgs e)
        {
            

            if (!ReadValidWeight(textBoxStart, out double start)) return;
            if (goalApplied && !CheckOrder(start, GameSettings.GoalWeight)) return;

            GameSettings.StartWeight = start;
            startApplied = true;

        }

        private void Button2_Apply(object sender, EventArgs e)
        {
            

            if (!ReadValidWeight(textBoxFinal, out double goal)) return;
            if (startApplied && !CheckOrder(GameSettings.StartWeight, goal)) return;

            GameSettings.GoalWeight = goal;
            goalApplied = true;
        }

        
        private void StartGame_Click(object sender, EventArgs e)
        { 
            if(!startApplied || !goalApplied)
            {
                MessageBox.Show("Please apply both starting and final weights.", "Invalid weights");
                return;
            }


            GameScreen gameScreen = new GameScreen();
            gameScreen.Show();
            this.Hide();
        
        }
    }
}
