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
        private Button button2;
        private Label label1;
        private Label label2;
        private Label labelwght;
        private Label labelgoal;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameScreen));
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelwght = new System.Windows.Forms.Label();
            this.labelgoal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Control;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button1.Location = new System.Drawing.Point(1569, -1);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(354, 141);
            this.button1.TabIndex = 0;
            this.button1.Text = "To Menu";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.To_Menu);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.button2.Location = new System.Drawing.Point(1569, 872);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(342, 197);
            this.button2.TabIndex = 1;
            this.button2.Text = "Throw a die";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Button2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(429, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 33);
            this.label1.TabIndex = 2;
            this.label1.Text = "Current weight";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(89, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 33);
            this.label2.TabIndex = 3;
            this.label2.Text = "To goal:";
            // 
            // labelwght
            // 
            this.labelwght.AutoSize = true;
            this.labelwght.BackColor = System.Drawing.Color.White;
            this.labelwght.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelwght.Location = new System.Drawing.Point(665, 25);
            this.labelwght.Name = "labelwght";
            this.labelwght.Size = new System.Drawing.Size(62, 33);
            this.labelwght.TabIndex = 4;
            this.labelwght.Text = "0kg";
            // 
            // labelgoal
            // 
            this.labelgoal.AutoSize = true;
            this.labelgoal.BackColor = System.Drawing.Color.White;
            this.labelgoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.labelgoal.Location = new System.Drawing.Point(224, 25);
            this.labelgoal.Name = "labelgoal";
            this.labelgoal.Size = new System.Drawing.Size(70, 33);
            this.labelgoal.TabIndex = 5;
            this.labelgoal.Text = "0 kg";
            // 
            // GameScreen
            // 
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1904, 1041);
            this.Controls.Add(this.labelgoal);
            this.Controls.Add(this.labelwght);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.DoubleBuffered = true;
            this.Name = "GameScreen";
            this.Text = "GameScreen";
            this.Load += new System.EventHandler(this.GameScreen_Load_1);
            this.Resize += new System.EventHandler(this.GameScreen_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private int currentTileIndex = 0;
        
        private void GameScreen_Load_1(object sender, EventArgs e)
        {
            originalsize = this.Size;
            foreach (Control control in this.Controls)
            {
                controlBounds[control] = control.Bounds;                        // Zapisanie początkowych wymiarów i pozycji kontrolek
                controlFonts[control] = control.Font;                           // Zapisanie początkowych czcionek kontrolek
                weight = GameSettings.StartWeight;
                goal = GameSettings.GoalWeight;
            }

            // Ustawianie rozmiaru okna

            GameSettings.ApplyToWindow(this);
            UpdateWeightLabel(weight, goal);
        }

        private void To_Menu(object sender, EventArgs e)
        {
            Menu menu = new Menu();                                             // Tworzenie nowego obiektu Menu
            menu.Show();                                                       // Wyświetlanie okna Menu
            this.Hide();                                                       // Ukrywanie bieżącego okna GameScreen
        }

        private void GameScreen_Resize(object sender, EventArgs e)
        {
            float xRatio = (float)this.Width / originalsize.Width;             // Obliczenie współczynnika skalowania w poziomie
            float yRatio = (float)this.Height / originalsize.Height;          // Obliczenie współczynnika skalowania w pionie
            float fontRatio = Math.Min(xRatio, yRatio);                       // Obliczenie współczynnika skalowania czcionki
            foreach (Control control in this.Controls)                        // Iteracja przez wszystkie kontrolki w formularzu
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
                if (!ReferenceEquals(oldFont, originalFont))                    // Sprawdzenie, czy stary font nie jest tym samym obiektem co oryginalny font
                    oldFont.Dispose();
            }
        }


        /* 
         Debbuger do wyświetlania indeksów pól na planszy w celach testowych.
        
         private const bool ShowTileOverlay = false;

             protected override void OnPaint(PaintEventArgs e)
             {
                 base.OnPaint(e);
                 if (!ShowTileOverlay) return;

                 using (Font f = new Font("Arial", Math.Max(7f, ClientSize.Height / 90f)))
                 {
                     for (int i = 0; i < Board.Count; i++)
                     {
                         Rectangle r = Board.GetTileBounds(i, ClientSize);
                         e.Graphics.DrawRectangle(Pens.Red, r);
                         e.Graphics.DrawString(i + " " + Board.Tiles[i], f, Brushes.Red, r.X + 2, r.Y + 2);
                     }
                 }
             }

         */
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Board.Count == 0)
            { return; }                                                                                                             // Sprawdzenie, czy plansza nie jest pusta

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;                                            // Włączenie wygładzania krawędzi dla lepszej jakości rysowania
            Rectangle tileBounds = Board.GetTileBounds(currentTileIndex, ClientSize);                                               // Pobranie prostokąta reprezentującego aktualne pole na planszy
            Point center = Board.GetTileCenter(currentTileIndex, ClientSize);                                                       // Pobranie współrzędnych środka prostokąta reprezentującego aktualne pole na planszy
            int baseSize = Math.Max(14, (int)(Math.Min(tileBounds.Width, tileBounds.Height) * 0.65f));                              // Obliczenie podstawowego rozmiaru dla rysowania trójkąta i koła
            int circleDiameter = (int)(baseSize * 0.56f);                                                                           // Średnica koła
            int circleRadius = circleDiameter / 2;                                                                                  // Promień koła
            int triangleHeight = (int)(baseSize * 0.52f);                                                                           // Wysokość trójkąta
            int triangleHalfWidth = (int)(circleDiameter * 0.44f);                                                                  // Połowa szerokości trójkąta, by lepiej pasował do koła

            int yOffset = (int)(baseSize * 0.5f);                                                                                   // Dodatkowe przesunięcie w pionie, aby trójkąt nie nachodził na krawędź prostokąta

            Point tip = new Point(center.X, center.Y + yOffset);                                                                    // Wierzchołek trójkąta skierowanego w dół, przesunięty w dół o yOffset
            int triangleTopY = tip.Y - triangleHeight;                                                                               // Obliczenie współrzędnej Y wierzchołka trójkąta
            Point[] trianglePoints =                                                                                                // Punkty wierzchołków
            {
                new Point(tip.X - triangleHalfWidth, triangleTopY),                                                                  // Lewy wierzchołek trójkąta
                new Point(tip.X + triangleHalfWidth, triangleTopY),                                                                 // Prawy wierzchołek trójkąta
                tip
            };
            int circleCenterY = triangleTopY - (int)(circleRadius * 0.45f);                                                         // Przesunięcie koła, by nie nachodziło na trójkąt
            Rectangle circleRect = new Rectangle(
                center.X - circleRadius,
                circleCenterY - circleRadius,
                circleDiameter,
                circleDiameter
            );
            float strokeWidth = Math.Max(2f, 1f);                                                                                   // Ustalanie grubości obramowania w zależności od rozmiaru planszy

            using (Brush pieceBrush = new SolidBrush(Color.DarkRed))                                                                // Nowy obiekt pędzla o kolorze ciemnoczerwonym
            using (Pen borderPen = new Pen(Color.White, strokeWidth))                                                               // Nowy obiekt pióra o kolorze białym i określonej grubości
            {
                e.Graphics.DrawPolygon(borderPen, trianglePoints);                                                                  // Rysowanie obramowania trójkąta
                e.Graphics.FillPolygon(pieceBrush, trianglePoints);                                                                 // Wypełnianie trójkąta kolorem ciemnoczerwonym

                e.Graphics.DrawEllipse(borderPen, circleRect);                                                                      // Rysowanie obramowania koła
                e.Graphics.FillEllipse(pieceBrush, circleRect);                                                                     // Wypełnianie koła kolorem ciemnoczerwonym
            }
        
        
        }
        private void Button2_Click(object sender, EventArgs e)
        {
            int dieRoll = new Random().Next(1, 5);                             //Losowanie liczby od 1 do 4
            currentTileIndex = (currentTileIndex + dieRoll) % Board.Count;                     // Aktualizacja indeksu pola na planszy po rzucie kostką
            button2.Text = "Throw a die (" + dieRoll + ")";                        // Aktualizacja tekstu przycisku z wynikiem rzutu kostką
                                                                   // Zapisanie ostatniego wyniku rzutu kostką
            this.Invalidate();                                                   // Wywołanie metody Invalidate w celu odświeżenia formularza i wywołania zdarzenia OnPaint

        }
        private double  weight;                                   // Przykładowa waga, można ją zmienić na dynamiczną w zależności od logiki gry
        private double goal;                                      // Przykładowy cel, można go zmienić na dynamiczny w zależności od logiki gry
        private void UpdateWeightLabel(double weight, double goal)
        {
            labelwght.Text = weight.ToString("0.#") + " kg";                    // Obecna waga
            labelgoal.Text = Math.Abs(weight - goal).ToString("0.#") + " kg";   // Waga do celu
        } 
    }
}
