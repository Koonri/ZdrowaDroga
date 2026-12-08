using System;
using System.Drawing;

namespace WindowsFormsApp1
{
    public enum TileType
    {
        Start,
        Empty,
        Event,
        Ciekawostka
    }

    /// <summary>
    /// Board layout taken from the background drawing: a ring of 34 tiles on a 12 x 7 grid.
    /// Index 0 is Start (bottom-left) and the order runs clockwise:
    /// up the left column, along the top, down the right column, back along the bottom.
    /// Positions are stored as fractions of the background image, so they follow any window size.
    /// </summary>
    public static class Board
    {
        public const int Columns = 12;
        public const int Rows = 7;

        // Outer edge of the tile ring as a fraction (0..1) of the background image.
        // Measured on the 2560 x 1400 drawing: x 329..1917, y 162..1092.
        private const float BoardLeft = 0.1285f;
        private const float BoardTop = 0.1157f;
        private const float BoardWidth = 0.6203f;
        private const float BoardHeight = 0.6643f;

        public static readonly TileType[] Tiles =
        {
            TileType.Start,        // 0   bottom-left corner

            TileType.Empty,        // 1   left column, going up
            TileType.Event,        // 2
            TileType.Ciekawostka,  // 3
            TileType.Empty,        // 4
            TileType.Event,        // 5

            TileType.Empty,        // 6   top-left corner

            TileType.Empty,        // 7   top row, going right
            TileType.Empty,        // 8
            TileType.Ciekawostka,  // 9
            TileType.Empty,        // 10
            TileType.Event,        // 11
            TileType.Empty,        // 12
            TileType.Event,        // 13
            TileType.Empty,        // 14
            TileType.Ciekawostka,  // 15
            TileType.Empty,        // 16

            TileType.Empty,        // 17  top-right corner

            TileType.Empty,        // 18  right column, going down
            TileType.Ciekawostka,  // 19
            TileType.Empty,        // 20
            TileType.Event,        // 21
            TileType.Empty,        // 22

            TileType.Ciekawostka,  // 23  bottom-right corner

            TileType.Empty,        // 24  bottom row, going left
            TileType.Event,        // 25
            TileType.Empty,        // 26
            TileType.Ciekawostka,  // 27
            TileType.Empty,        // 28
            TileType.Ciekawostka,  // 29
            TileType.Empty,        // 30
            TileType.Event,        // 31
            TileType.Empty,        // 32
            TileType.Empty         // 33  last tile before Start
        };

        public static int Count
        {
            get { return Tiles.Length; }
        }

        /// <summary>Grid cell (column, row) of a tile. The index wraps around, so 34 is Start again.</summary>
        public static Point GetCell(int index)
        {
            index = ((index % Count) + Count) % Count;

            if (index == 0) return new Point(0, Rows - 1);                    // Start
            if (index <= 5) return new Point(0, Rows - 1 - index);            // left column, up
            if (index <= 17) return new Point(index - 6, 0);                  // top row, right
            if (index <= 22) return new Point(Columns - 1, index - 17);       // right column, down
            return new Point(Columns - 1 - (index - 23), Rows - 1);           // bottom row, left
        }

        /// <summary>Tile rectangle in client coordinates for the current window size.</summary>
        public static Rectangle GetTileBounds(int index, Size clientSize)
        {
            Point cell = GetCell(index);

            float boardX = BoardLeft * clientSize.Width;
            float boardY = BoardTop * clientSize.Height;
            float tileW = BoardWidth * clientSize.Width / Columns;
            float tileH = BoardHeight * clientSize.Height / Rows;

            // Edges are rounded separately so neighbouring tiles never leave gaps.
            int left = (int)Math.Round(boardX + cell.X * tileW);
            int top = (int)Math.Round(boardY + cell.Y * tileH);
            int right = (int)Math.Round(boardX + (cell.X + 1) * tileW);
            int bottom = (int)Math.Round(boardY + (cell.Y + 1) * tileH);

            return new Rectangle(left, top, right - left, bottom - top);
        }

        /// <summary>Centre of a tile, handy for placing the pawn.</summary>
        public static Point GetTileCenter(int index, Size clientSize)
        {
            Rectangle r = GetTileBounds(index, clientSize);
            return new Point(r.X + r.Width / 2, r.Y + r.Height / 2);
        }
    }
}
