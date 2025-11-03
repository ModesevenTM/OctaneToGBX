using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OctaneToGbx
{
    public class Translator
    {
        public static Dictionary<string, Piece> pieceData = [];
        public static Dictionary<string, JToken> wiiPieceData = [];
    }
}
