using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace prodruler.src
{
    internal class Production
    {
        public enum Tool
        {
            Ruler,
            Plate,
            Prism
        }
        public static Tool? GetToolFromName(string name)
        {
            name = name.Trim().ToLower();
            switch (name)
            {
                case "линейки": return Tool.Ruler;
                case "плиты": return Tool.Plate;
                case "призмы": return Tool.Prism;
                default: return null;
            }
        }
    }
}
