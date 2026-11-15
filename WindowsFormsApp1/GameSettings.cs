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
        public static Size WindowSize = new Size(1920, 1080);

        public static void ApplyToWindow(Form form)
        {
            form.Size = WindowSize;
            form.StartPosition = FormStartPosition.Manual;
            form.Size = WindowSize;
            Rectangle area = Screen.PrimaryScreen.WorkingArea;
            form.Location = new Point(
                (area.Width - form.Width) / 2,
                (area.Height - form.Height) / 2);

        }
    }
}
