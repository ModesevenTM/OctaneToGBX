using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OctaneToGbx
{
    public class Piece
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public int Depth { get; set; }

        public Piece(int width, int height, int depth)
        {
            Width = width;
            Height = height;
            Depth = depth;
        }
    }
}
