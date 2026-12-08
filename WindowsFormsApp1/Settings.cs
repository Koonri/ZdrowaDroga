using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Settings : Form
    {
        private Size originalsize;
        private readonly Dictionary<Control, Rectangle> controlBounds = new Dictionary<Control, Rectangle>();
        private readonly Dictionary<Control, Font> controlFonts = new Dictionary<Control, Font>();
        public Settings()
        {
            InitializeComponent();
        }

        private void ReturnToMenu(object sender, EventArgs e) // przejście do menu
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            originalsize = this.Size;
            foreach (Control control in this.Controls)
            {
                controlBounds[control] = control.Bounds;
                controlFonts[control] = control.Font;
            }

            GameSettings.ApplyToWindow(this);

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;


            if (GameSettings.Fullscreen)
            {
                comboBox1.SelectedItem = "Fullscreen";
            }
            else
            {
                comboBox1.SelectedItem = GameSettings.WindowSize.Width + "x" + GameSettings.WindowSize.Height;
            }
            if (comboBox1.SelectedIndex < 0)
            {
                comboBox1.SelectedIndex = comboBox1.Items.Count - 1;
            }
        }

        private void Settings_Resize(object sender, EventArgs e)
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

        private void Apply(object sender, EventArgs e)
        {
            string choice = comboBox1.SelectedItem.ToString();
            if (choice == null) return;
            if (choice == "Fullscreen")
            {
               GameSettings.Fullscreen = true;
            }
            else
            {
                string[] dimensions = choice.Split('x');
                int width = int.Parse(dimensions[0]);
                int height = int.Parse(dimensions[1]);
                GameSettings.WindowSize = new Size(width, height);
                GameSettings.Fullscreen = false;
            }
            GameSettings.ApplyToWindow(this);
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }
    }
}
