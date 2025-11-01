using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OctaneToGbx
{
    public class Piece(int width, int height, int depth)
    {
        public int Width { get; set; } = width;
        public int Height { get; set; } = height;
        public int Depth { get; set; } = depth;
    }
}
