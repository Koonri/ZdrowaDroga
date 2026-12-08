using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public static class GameSettings
    {
        public static bool Fullscreen = true;
        public static Size WindowSize = new Size(1920, 1080);
        public static double StartWeight = 80;   // Przykładowa waga początkowa, zmienna w ekranie startowym gry.
        public static double GoalWeight = 70;  // Przykładowa waga docelowa, zmienna w ekranie startowym gry.
        public static void ApplyToWindow(Form form)
        {
            form.Size = WindowSize;
            form.StartPosition = FormStartPosition.Manual;
            form.Size = WindowSize;
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            if(Fullscreen)
            {
                form.FormBorderStyle = FormBorderStyle.None;
                form.WindowState = FormWindowState.Maximized;
            }
            else
            {
                form.WindowState = FormWindowState.Normal;
                form.Location = new Point(
                (area.Width - form.Width) / 2,
                (area.Height - form.Height) / 2);
            }
            

        }
    }
}
