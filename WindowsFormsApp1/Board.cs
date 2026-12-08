using System;
using System.Drawing;

namespace WindowsFormsApp1
{
    public enum TileType                                        // Możliwe typy pól na planszy
    {
        Start,                                                  // Pole startowe
        Empty,                                                  // Pole puste
        Event,                                                  // Pole z wydarzeniem
        Ciekawostka
    }

    
    public static class Board
    {
        public const int Columns = 12;                          // Liczba kolumn i wierszy na planszy
        public const int Rows = 7;

        
        private const float BoardLeft = 0.1285f;                // Współczynniki określające położenie planszy
        private const float BoardTop = 0.1157f;
        private const float BoardWidth = 0.6203f;
        private const float BoardHeight = 0.6643f; 

        public static readonly TileType[] Tiles =   // Tablica zindeksowanych pól na planszy, określająca typ każdego pola
        {
            TileType.Start,        // 0   B-L corner 

            TileType.Empty,        // 1   Lc
            TileType.Event,        // 2
            TileType.Ciekawostka,  // 3
            TileType.Empty,        // 4
            TileType.Event,        // 5

            TileType.Empty,        // 6   T-L corner

            TileType.Empty,        // 7   Tr, right
            TileType.Empty,        // 8
            TileType.Ciekawostka,  // 9
            TileType.Empty,        // 10
            TileType.Event,        // 11
            TileType.Empty,        // 12
            TileType.Event,        // 13
            TileType.Empty,        // 14
            TileType.Ciekawostka,  // 15
            TileType.Empty,        // 16

            TileType.Empty,        // 17  T-R corner

            TileType.Empty,        // 18  Rc
            TileType.Ciekawostka,  // 19
            TileType.Empty,        // 20
            TileType.Event,        // 21
            TileType.Empty,        // 22

            TileType.Ciekawostka,  // 23  B-R corner

            TileType.Empty,        // 24  Br
            TileType.Event,        // 25
            TileType.Empty,        // 26
            TileType.Ciekawostka,  // 27
            TileType.Empty,        // 28
            TileType.Ciekawostka,  // 29
            TileType.Empty,        // 30
            TileType.Event,        // 31
            TileType.Empty,        // 32
            TileType.Empty         // 33  
        };

        public static int Count                                             // Zwraca liczbę wszystkich pól na planszy
        {
            get { return Tiles.Length; }                                    // Liczba wszystkich pól na planszy
        }

        public static Point GetCell(int index)
        {
            index = ((index % Count) + Count) % Count;

            if (index == 0) return new Point(0, Rows - 1);                    // Start
            if (index <= 5) return new Point(0, Rows - 1 - index);            // left column, up
            if (index <= 17) return new Point(index - 6, 0);                  // top row, right
            if (index <= 22) return new Point(Columns - 1, index - 17);       // right column, down
            return new Point(Columns - 1 - (index - 23), Rows - 1);           // bottom row, left
        }

        
        public static Rectangle GetTileBounds(int index, Size clientSize)
        {
            Point cell = GetCell(index);                                     // Pobranie współrzędnych komórki na planszy dla danego indeksu

            float boardX = BoardLeft * clientSize.Width;                     // Obliczenie współrzędnych planszy
            float boardY = BoardTop * clientSize.Height;
            float tileW = BoardWidth * clientSize.Width / Columns;          // Obliczenie szerokości i wysokości pojedynczego pola
            float tileH = BoardHeight * clientSize.Height / Rows;


            int left = (int)Math.Round(boardX + cell.X * tileW);            // Obliczenie współrzędnych prostokąta dla danej komórki
            int top = (int)Math.Round(boardY + cell.Y * tileH);
            int right = (int)Math.Round(boardX + (cell.X + 1) * tileW);
            int bottom = (int)Math.Round(boardY + (cell.Y + 1) * tileH);

            return new Rectangle(left, top, right - left, bottom - top); 
        }

        
        public static Point GetTileCenter(int index, Size clientSize)       // Pobranie współrzędnych środka prostokąta dla danej komórki
        {
            Rectangle r = GetTileBounds(index, clientSize);
            return new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
        }
    }
}
